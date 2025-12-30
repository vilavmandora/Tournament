using Scorer.Model;

namespace Scorer.libs
{
    // TournamentRule class definition
    public class TournamentRule
    {
        public int KillPoints { get; set; } = 10;
        public int GrenadeBonus { get; set; } = 5;
        public int FinishPoints { get; set; } = 15;
        public int Team { get; set; } = 2;
        public int Killer { get; set; } = 1;
        public int Victim { get; set; } = 0;
    }

    public class RuleEngine
    {
        public int CalculatePoints(GameEvent evt, TournamentRule rule, int teamId, int playerId)
        {
            int points = 0;

            if (evt.Type == "KILL")
                points += rule.KillPoints;

            if (evt.Weapon == "Grenade")
                points += rule.GrenadeBonus;

            if (evt.Type == "FINISH")
                points += rule.FinishPoints;

            if(evt.Team == teamId.ToString())
                points += rule.Team;

            if(evt.Killer == playerId.ToString())
                points += rule.Killer;

            if(evt.Victim == playerId.ToString())
                points += rule.Victim;

            return points;
        }
    }
}
