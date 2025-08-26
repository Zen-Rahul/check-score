using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SignalRHubApp.Models;

namespace SignalRHubApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScoreController : ControllerBase
    {
        private readonly IHubContext<ScoreHub> _hubContext;

        public ScoreController(IHubContext<ScoreHub> hubContext)
        {
            _hubContext = hubContext;
        }

        [HttpPost("cricket")]
        public async Task<IActionResult> PublishCricketScore([FromBody] CricketScore score)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveCricketScore", score);
            return Ok("Cricket score published successfully");
        }

        [HttpPost("football")]
        public async Task<IActionResult> PublishFootballScore([FromBody] FootballScore score)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveFootballScore", score);
            return Ok("Football score published successfully");
        }

        [HttpPost("cricket/sample")]
        public async Task<IActionResult> PublishSampleCricketScore()
        {
            var sampleScore = new CricketScore
            {
                Batsman = "Virat Kohli",
                Bowler = "James Anderson",
                Runs = 156,
                Wickets = 3,
                Over = "32.4",
                Commentary = "Magnificent cover drive for four! Kohli is in sublime form today."
            };

            await _hubContext.Clients.All.SendAsync("ReceiveCricketScore", sampleScore);
            return Ok("Sample cricket score published successfully");
        }

        [HttpPost("football/sample")]
        public async Task<IActionResult> PublishSampleFootballScore()
        {
            var sampleScore = new FootballScore
            {
                HomeTeam = "Manchester United",
                AwayTeam = "Liverpool",
                HomeGoals = 2,
                AwayGoals = 1,
                Minute = "67'",
                Scorer = "Marcus Rashford",
                Commentary = "GOAL! Rashford scores a stunning goal from outside the box!"
            };

            await _hubContext.Clients.All.SendAsync("ReceiveFootballScore", sampleScore);
            return Ok("Sample football score published successfully");
        }
    }
}
