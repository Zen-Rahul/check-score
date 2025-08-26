using Microsoft.AspNetCore.SignalR;

namespace SignalRHubApp
{
    public class ScoreHub : Hub
    {
        public async Task PublishCricketScore(Models.CricketScore score)
        {
            await Clients.All.SendAsync("ReceiveCricketScore", score);
        }

        public async Task PublishFootballScore(Models.FootballScore score)
        {
            await Clients.All.SendAsync("ReceiveFootballScore", score);
        }
    }
}
