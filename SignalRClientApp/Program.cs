
using Microsoft.AspNetCore.SignalR.Client;
using System.Text.Json;

Console.WriteLine("Starting SignalR Score Client...");

var connection = new HubConnectionBuilder()
	.WithUrl("http://localhost:5079/scoreHub")
	.Build();

connection.On<object>("ReceiveCricketScore", score =>
{
	Console.WriteLine($"Cricket Score Update: {JsonSerializer.Serialize(score)}");
});

connection.On<object>("ReceiveFootballScore", score =>
{
	Console.WriteLine($"Football Score Update: {JsonSerializer.Serialize(score)}");
});

await connection.StartAsync();
Console.WriteLine("Connected to the hub. Listening for score updates...");
Console.WriteLine("Press any key to exit.");
Console.ReadKey();
