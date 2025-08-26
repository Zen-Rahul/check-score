namespace SignalRHubApp.Models
{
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
