using Microsoft.AspNetCore.SignalR;
using Scorer.Dtos;
using Scorer.Hub;

namespace Scorer.Services.LiveScore
{
    public class LiveScoreService : ILiveScoreService
    {
        private readonly IHubContext<GameHub> _hubContext;

        public LiveScoreService(IHubContext<GameHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task BroadcastScoreUpdateAsync(int matchId, UpdatePlayerScoreDto scoreUpdate)
        {
            var groupName = $"match-{matchId}";
            await _hubContext.Clients.Group(groupName).SendAsync("ReceiveScoreUpdate", new
            {
                MatchId = matchId,
                PlayerId = scoreUpdate.PlayerId,
                Score = scoreUpdate.Score,
                Timestamp = DateTime.UtcNow
            });
        }

        public async Task BroadcastMatchEventAsync(int matchId, GameEventDto gameEvent)
        {
            var groupName = $"match-{matchId}";
            await _hubContext.Clients.Group(groupName).SendAsync("ReceiveMatchEvent", gameEvent);
        }

        public async Task BroadcastLiveMatchUpdateAsync(int matchId, LiveMatchDto liveMatch)
        {
            var groupName = $"match-{matchId}";
            await _hubContext.Clients.Group(groupName).SendAsync("ReceiveLiveMatchUpdate", liveMatch);
        }

        public async Task SendMatchUpdateToGroupAsync(string groupName, object data)
        {
            await _hubContext.Clients.Group(groupName).SendAsync("ReceiveMatchUpdate", data);
        }
    }
}





