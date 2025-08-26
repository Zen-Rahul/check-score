using Microsoft.AspNetCore.Mvc;
using SignalRPublisher.Models;
using SignalRPublisher.Services;

namespace SignalRPublisher.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublisherController : ControllerBase
    {
        private readonly ScorePublishingService _scoreService;
        private readonly ILogger<PublisherController> _logger;

        public PublisherController(ScorePublishingService scoreService, ILogger<PublisherController> logger)
        {
            _scoreService = scoreService;
            _logger = logger;
        }

        [HttpPost("cricket/sample")]
        public async Task<IActionResult> PublishSampleCricket()
        {
            try
            {
                var result = await _scoreService.PublishSampleCricketScore();
                return Ok(new { success = result, message = result ? "Sample cricket score published successfully" : "Failed to publish cricket score" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing sample cricket score");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpPost("football/sample")]
        public async Task<IActionResult> PublishSampleFootball()
        {
            try
            {
                var result = await _scoreService.PublishSampleFootballScore();
                return Ok(new { success = result, message = result ? "Sample football score published successfully" : "Failed to publish football score" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing sample football score");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpPost("cricket")]
        public async Task<IActionResult> PublishCricket([FromBody] CricketScore score)
        {
            try
            {
                if (score == null)
                {
                    return BadRequest(new { success = false, message = "Invalid cricket score data" });
                }

                var result = await _scoreService.PublishCricketScore(score);
                return Ok(new { success = result, message = result ? "Cricket score published successfully" : "Failed to publish cricket score" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing cricket score");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }

        [HttpPost("football")]
        public async Task<IActionResult> PublishFootball([FromBody] FootballScore score)
        {
            try
            {
                if (score == null)
                {
                    return BadRequest(new { success = false, message = "Invalid football score data" });
                }

                var result = await _scoreService.PublishFootballScore(score);
                return Ok(new { success = result, message = result ? "Football score published successfully" : "Failed to publish football score" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error publishing football score");
                return StatusCode(500, new { success = false, message = "Internal server error" });
            }
        }
    }
}
