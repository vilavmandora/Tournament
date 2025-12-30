using Microsoft.AspNetCore.SignalR;
using Scorer.Dtos;
using Scorer.Hub;

namespace Scorer.Services.LiveScore
{
    public interface ILiveScoreService
    {
        Task BroadcastScoreUpdateAsync(int matchId, UpdatePlayerScoreDto scoreUpdate);
        Task BroadcastMatchEventAsync(int matchId, GameEventDto gameEvent);
        Task BroadcastLiveMatchUpdateAsync(int matchId, LiveMatchDto liveMatch);
        Task SendMatchUpdateToGroupAsync(string groupName, object data);
    }
}





