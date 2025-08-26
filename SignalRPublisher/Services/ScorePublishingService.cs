using SignalRPublisher.Models;
using Newtonsoft.Json;
using System.Text;

namespace SignalRPublisher.Services
{
    public class ScorePublishingService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public ScorePublishingService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<bool> PublishCricketScore(CricketScore score)
        {
            try
            {
                var hubUrl = _configuration["SignalRHub:BaseUrl"] ?? "http://localhost:5079";
                var json = JsonConvert.SerializeObject(score);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync($"{hubUrl}/api/score/cricket", content);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> PublishFootballScore(FootballScore score)
        {
            try
            {
                var hubUrl = _configuration["SignalRHub:BaseUrl"] ?? "http://localhost:5079";
                var json = JsonConvert.SerializeObject(score);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync($"{hubUrl}/api/score/football", content);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> PublishSampleCricketScore()
        {
            try
            {
                var hubUrl = _configuration["SignalRHub:BaseUrl"] ?? "http://localhost:5079";
                var response = await _httpClient.PostAsync($"{hubUrl}/api/score/cricket/sample", null);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> PublishSampleFootballScore()
        {
            try
            {
                var hubUrl = _configuration["SignalRHub:BaseUrl"] ?? "http://localhost:5079";
                var response = await _httpClient.PostAsync($"{hubUrl}/api/score/football/sample", null);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
