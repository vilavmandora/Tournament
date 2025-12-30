using Scorer.Data;
using Scorer.Dtos;
using Scorer.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;

namespace Scorer.Services
{
    public class MatchService : IMatchService
    {
        private readonly AppDbContext _context;

        // Auto-score management
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<int, CancellationTokenSource> _autoScoreTasks = new();
        private readonly IServiceScopeFactory _scopeFactory;

        public MatchService(AppDbContext context, IServiceScopeFactory scopeFactory)
        {
            _context = context;
            _scopeFactory = scopeFactory;
        }

        public async Task<bool> StartAutoScoreAsync(int matchId)
        {
            if (_autoScoreTasks.ContainsKey(matchId)) return false; // Already running

            var cts = new CancellationTokenSource();
            _autoScoreTasks.TryAdd(matchId, cts);

            // Update status to 'live'
            using (var scope = _scopeFactory.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var match = await context.Match.FirstOrDefaultAsync(m => m.Matchid == matchId);
                if (match != null)
                {
                    match.Status = "live";
                    await context.SaveChangesAsync();
                }
            }

            // Start background task
            _ = Task.Run(() => AutoScoreLoopAsync(matchId, cts.Token));

            return true;
        }

        public async Task<bool> StopAutoScoreAsync(int matchId)
        {
            if (_autoScoreTasks.TryRemove(matchId, out var cts))
            {
                cts.Cancel();
                
                // Do not update status to 'completed' here.
                // Stopping auto-score should just stop the timer.
                // The user will manually click "Finish Match" to complete it.
                using (var scope = _scopeFactory.CreateScope())
                {
                    // Optional: Log stopping? Or just do nothing.
                }


                return true;
            }
            return false;
        }

        private async Task AutoScoreLoopAsync(int matchId, CancellationToken token)
        {
            var random = new Random();

            while (!token.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                        var scoreService = scope.ServiceProvider.GetRequiredService<IScoreService>();

                        // Get players in the match
                        var match = await context.Match
                            .Include(m => m.Players)
                            .FirstOrDefaultAsync(m => m.Matchid == matchId);

                        if (match == null || match.Players.Count == 0) break;

                        // Pick random player
                        var player = match.Players[random.Next(match.Players.Count)];

                        // Update score
                        var currentScore = await context.PlayerScore
                            .FirstOrDefaultAsync(ps => ps.MatchId == matchId && ps.PlayerId == player.PlayerId);

                        int newScore = (currentScore?.Score ?? 0) + 1;
                        int tournamentId = int.Parse(match.Tournamentid); // Assuming valid int

                        await scoreService.UpdatePlayerScoreAsync(new UpdatePlayerScoreDto
                        {
                            MatchId = matchId,
                            PlayerId = player.PlayerId,
                            TournamentId = tournamentId,
                            Score = newScore
                        });
                    }

                    // Wait 5 seconds
                    await Task.Delay(5000, token);
                }
                catch (TaskCanceledException) { break; }
                catch (Exception ex)
                {
                    Console.WriteLine($"Auto-score error for match {matchId}: {ex.Message}");
                    await Task.Delay(5000, token); // Wait before retry
                }
            }
        }


        public async Task<Match?> CreateMatchAsync(CreateMatchDto Dtos)
        {
            //Create Match
            var match = new Scorer.Model.Match
            {
                Tournamentid = Dtos.TournamentId.ToString(),
                Status = "not-started",
                Gameid = Dtos.GameId.ToString(),
                StartTime = DateTime.UtcNow,
                EndTime = DateTime.UtcNow.AddMinutes(90) // Default duration
            };

            // Link Teams
            var teamA = await _context.Team.FindAsync(Dtos.TeamAId);
            var teamB = await _context.Team.FindAsync(Dtos.TeamBId);

            if (teamA != null) match.Teams.Add(teamA);
            if (teamB != null) match.Teams.Add(teamB);

            // Link Players
            if (Dtos.Playerid != null && Dtos.Playerid.Any())
            {
                var players = await _context.Player
                    .Where(p => Dtos.Playerid.Contains(p.PlayerId))
                    .ToListAsync();
                
                foreach (var player in players)
                {
                    match.Players.Add(player);
                    // Initialize empty score for player
                    match.PlayerScores.Add(new PlayerScore 
                    { 
                        PlayerId = player.PlayerId, 
                        TournamentId = Dtos.TournamentId,
                        Score = 0
                    });
                }
            }
            else 
            {
                // Auto-add players from linked teams if none specified
                var teamIds = new List<int>();
                if (Dtos.TeamAId > 0) teamIds.Add(Dtos.TeamAId);
                if (Dtos.TeamBId > 0) teamIds.Add(Dtos.TeamBId);

                if (teamIds.Any())
                {
                    var teamPlayers = await _context.Player
                        .Where(p => teamIds.Contains(p.TeamId)) // Assuming Player has TeamId
                        .ToListAsync();

                    foreach (var player in teamPlayers)
                    {
                         if (!match.Players.Any(p => p.PlayerId == player.PlayerId))
                         {
                            match.Players.Add(player);
                            // Ensure PlayerScores not duplicated if logic re-runs (unlikely here but safe)
                            match.PlayerScores.Add(new PlayerScore 
                            { 
                                PlayerId = player.PlayerId, 
                                TournamentId = Dtos.TournamentId,
                                Score = 0
                            });
                         }
                    }
                }
            }

            _context.Match.Add(match);
            await _context.SaveChangesAsync();

            return match;
        }

        public async Task<List<Match>> GetActiveMatchesAsync()
        {
            return await _context.Match
                .Include(m => m.Tournament)
                .Include(m => m.Game)
                .Where(m => m.Status != "completed")
                .ToListAsync();
        }

        public async Task<List<Match>> GetAllMatchesAsync()
        {
            return await _context.Match
                .Include(m => m.Tournament)
                .Include(m => m.Game)
                .ToListAsync();
        }

        public async Task<Match?> GetMatchByIdAsync(int matchId)
        {
            return await _context.Match
                .Include(m => m.Tournament)
                .Include(m => m.Game)
                .Include(m => m.Teams)
                .Include(m => m.Players)
                .Include(m => m.PlayerScores)
                .FirstOrDefaultAsync(m => m.Matchid == matchId);
        }

        public async Task<List<GameEventDto>> GetRecentEventsAsync(int matchId, int count = 10)
        {
            return new List<GameEventDto>();
        }

        public async Task<LiveMatchDto?> GetLiveMatchAsync(int matchId)
        {
            var match = await _context.Match.FindAsync(matchId);
            if (match == null) return null;

            return new LiveMatchDto
            {
                MatchId = match.Matchid,
                MatchStatus = match.Status
            };
        }

        public async Task<bool> UpdateMatchStatusAsync(int matchId, string status, int minute = 0)
        {
            var match = await _context.Match.FindAsync(matchId);
            if (match == null) return false;

            match.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteMatchAsync(int matchId)
        {
            var match = await _context.Match
                .Include(m => m.PlayerScores)
                .Include(m => m.Teams)
                .Include(m => m.Players)
                .FirstOrDefaultAsync(m => m.Matchid == matchId);

            if (match == null) return false;

            // Remove related PlayerScores manually if cascade is not set
            if (match.PlayerScores.Any())
            {
                _context.PlayerScore.RemoveRange(match.PlayerScores);
            }
            
            // Clear relationships
            match.Teams.Clear();
            match.Players.Clear();

            _context.Match.Remove(match);
            
            try 
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting match: {ex.Message}");
                return false;
            }
        }
    }
}
