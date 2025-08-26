namespace SignalRPublisher.Models
{
    public class CricketScore
    {
        public string? Batsman { get; set; }
        public string? Bowler { get; set; }
        public int Runs { get; set; }
        public int Wickets { get; set; }
        public string? Over { get; set; }
        public string? Commentary { get; set; }
    }

    public class FootballScore
    {
        public string? HomeTeam { get; set; }
        public string? AwayTeam { get; set; }
        public int HomeGoals { get; set; }
        public int AwayGoals { get; set; }
        public string? Minute { get; set; }
        public string? Scorer { get; set; }
        public string? Commentary { get; set; }
    }
}
