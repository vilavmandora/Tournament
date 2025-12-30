using Microsoft.AspNetCore.SignalR;

namespace Scorer.Hub
{
    public class GameHub : Microsoft.AspNetCore.SignalR.Hub
    {
        // Join a specific match group to receive live updates
        public async Task JoinMatchGroup(int matchId)
        {
            var groupName = $"match-{matchId}";
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            await Clients.Caller.SendAsync("JoinedMatchGroup", matchId);
        }

        // Leave a specific match group
        public async Task LeaveMatchGroup(int matchId)
        {
            var groupName = $"match-{matchId}";
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            await Clients.Caller.SendAsync("LeftMatchGroup", matchId);
        }

        // Join tournament group for broader updates
        public async Task JoinTournamentGroup(int tournamentId)
        {
            var groupName = $"tournament-{tournamentId}";
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            await Clients.Caller.SendAsync("JoinedTournamentGroup", tournamentId);
        }

        // Leave tournament group
        public async Task LeaveTournamentGroup(int tournamentId)
        {
            var groupName = $"tournament-{tournamentId}";
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            await Clients.Caller.SendAsync("LeftTournamentGroup", tournamentId);
        }

        // Legacy method for backward compatibility
        public async Task SendScoreUpdate(string message)
        {
            await Clients.All.SendAsync("ReceiveScoreUpdate", message);
        }

        // Legacy group management methods for backward compatibility
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }

        // Handle client disconnection
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            // Clean up any groups the client was in if needed
            await base.OnDisconnectedAsync(exception);
        }


        //m
        public async Task Broadcast(GameEvent evt)
    {
        await Clients.All.SendAsync("LiveUpdate", evt);
    }
    }
}
