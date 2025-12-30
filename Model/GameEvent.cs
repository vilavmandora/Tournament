public class GameEvent
{
    public string MatchId { get; set; }
    public string Type { get; set; } // KILL / FINISH
    public string Killer { get; set; }
    public string Victim { get; set; }
    public string Weapon { get; set; }
    public string Team { get; set; }
}

