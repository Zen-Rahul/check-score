# SignalR Sports Score Broadcasting System

A real-time sports score broadcasting system built with SignalR that enables live cricket and football score updates to multiple clients.

## Project Structure

```
SignalR/
├── SignalRHubApp/          # ASP.NET Core Hub (Server)
├── SignalRClientApp/       # Console Client
├── SignalRWebClient/       # Web Client
├── SignalRPublisher/       # Message Publishing App
└── README.md
```

## Components

### 1. SignalRHubApp (Hub/Server)
- **Technology**: ASP.NET Core with SignalR
- **Purpose**: Central hub that broadcasts cricket and football scores to all connected clients
- **Port**: `http://localhost:5079`
- **Features**:
  - ScoreHub with methods to publish cricket and football scores
  - Structured score models with realistic sports data
  - Real-time broadcasting to all connected clients
  - REST API endpoints for score publishing
  - CORS configuration for cross-origin requests

#### Cricket Score Model
```csharp
public class CricketScore
{
    public string? Batsman { get; set; }
    public string? Bowler { get; set; }
    public int Runs { get; set; }
    public int Wickets { get; set; }
    public string? Over { get; set; }
    public string? Commentary { get; set; }
}
```

#### Football Score Model
```csharp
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
```

#### API Endpoints
- **POST** `/api/score/cricket` - Publish custom cricket score
- **POST** `/api/score/football` - Publish custom football score
- **POST** `/api/score/cricket/sample` - Publish sample cricket score
- **POST** `/api/score/football/sample` - Publish sample football score

### 2. SignalRClientApp (Console Client)
- **Technology**: .NET Console Application with SignalR Client
- **Purpose**: Command-line client that receives and displays score updates
- **Features**:
  - Connects to the SignalR hub
  - Receives real-time cricket and football score updates
  - Displays scores in JSON format in the console
  - Manual connection setup

### 3. SignalRWebClient (Web Client)
- **Technology**: ASP.NET Core Razor Pages with SignalR JavaScript Client
- **Port**: `http://localhost:5236`
- **Purpose**: Web-based client for viewing live scores in a browser
- **Features**:
  - **Manual Connection Control**: Connect/disconnect with custom hub URL
  - **Real-time Score Display**: Separate cards for current cricket and football scores
  - **Score History Table**: Complete history of all received scores with timestamps
  - **Rich Formatting**: HTML formatting with badges and styling
  - **Connection Status**: Visual indicator of connection state
  - **Responsive Design**: Bootstrap-based responsive interface
  - **Clear History**: Option to clear score history

### 4. SignalRPublisher (Message Publishing App) 🆕
- **Technology**: ASP.NET Core Razor Pages with HTTP Client
- **Purpose**: User-friendly interface for publishing scores to the SignalR hub
- **Features**:
  - **Quick Actions**: One-click buttons for sample cricket and football scores
  - **Custom Cricket Form**: Detailed form with batsman, bowler, runs, wickets, over, commentary
  - **Custom Football Form**: Detailed form with teams, goals, minute, scorer, commentary
  - **Real-time Feedback**: Success/error messages with auto-hide
  - **Form Validation**: Required field validation and input constraints
  - **Configurable Hub URL**: Easy configuration through appsettings.json
  - **Bootstrap UI**: Professional, responsive interface

## Getting Started

### Prerequisites
- .NET 8.0 or later
- Visual Studio 2022 or VS Code

### Running the Applications

#### 1. Start the SignalR Hub (Server) - REQUIRED FIRST
```bash
cd SignalRHubApp
dotnet run
```
The hub will start on `http://localhost:5079`

#### 2. Start the Publisher App (Recommended)
```bash
cd SignalRPublisher
dotnet run
```
Access the publisher interface in your browser at the displayed URL

#### 3. Start the Console Client (Optional)
```bash
cd SignalRClientApp
dotnet run
```

#### 4. Start the Web Client (Optional)
```bash
cd SignalRWebClient
dotnet run
```
Open browser and navigate to `http://localhost:5236`

## Usage

### Method 1: Using the Publisher App (Recommended)
1. Open the SignalRPublisher web interface
2. Use **Quick Actions** for instant sample scores
3. Use **Custom Forms** for detailed, realistic scores
4. Get real-time feedback on publishing success/failure

### Method 2: Using API Endpoints Directly
You can still use cURL or Postman to send scores:

```bash
# Sample scores
curl -X POST http://localhost:5079/api/score/cricket/sample
curl -X POST http://localhost:5079/api/score/football/sample

# Custom cricket score
curl -X POST http://localhost:5079/api/score/cricket \
-H "Content-Type: application/json" \
-d '{
  "batsman": "MS Dhoni",
  "bowler": "Trent Boult",
  "runs": 89,
  "wickets": 2,
  "over": "18.3",
  "commentary": "Dhoni finishes in style with a massive six!"
}'

# Custom football score
curl -X POST http://localhost:5079/api/score/football \
-H "Content-Type: application/json" \
-d '{
  "homeTeam": "Barcelona",
  "awayTeam": "Real Madrid",
  "homeGoals": 3,
  "awayGoals": 2,
  "minute": "90+3",
  "scorer": "Lionel Messi",
  "commentary": "GOAL! Messi scores a last-minute winner in El Clasico!"
}'
```

## Testing the Complete System

### Full System Test:
1. **Start Hub**: `cd SignalRHubApp && dotnet run`
2. **Start Publisher**: `cd SignalRPublisher && dotnet run`
3. **Start Web Client**: `cd SignalRWebClient && dotnet run`
4. **Start Console Client**: `cd SignalRClientApp && dotnet run`

### Publish Test Scores:
1. Open the Publisher web interface
2. Click "Publish Sample Cricket Score"
3. Click "Publish Sample Football Score"
4. Fill out custom forms and publish
5. Watch real-time updates in both web and console clients

## Features

- **Real-time Updates**: Instant score broadcasting to all connected clients
- **Multiple Client Types**: Support for console, web, and custom clients
- **Structured Data**: Rich score models with detailed sports information
- **Scalable Architecture**: Hub-based design allows unlimited clients
- **User-Friendly Publishing**: Web-based interface for easy score management
- **Cross-platform**: Runs on Windows, macOS, and Linux
- **Responsive Design**: Works on desktop and mobile devices
- **Score History**: Complete audit trail of all published scores
- **Manual Connection Control**: Connect/disconnect on demand
- **Configuration**: Easy setup through configuration files

## Technology Stack

- **Backend**: ASP.NET Core, SignalR
- **Frontend**: Razor Pages, JavaScript, Bootstrap 5, SignalR JS Client
- **Client**: .NET Console Application, SignalR .NET Client
- **Data Format**: JSON serialization for score transmission
- **HTTP Client**: For publisher-to-hub communication

## Architecture Overview

```
┌─────────────────┐    HTTP API    ┌─────────────────┐    SignalR     ┌─────────────────┐
│  SignalRPublisher│ ─────────────→ │  SignalRHubApp  │ ─────────────→ │  SignalRWebClient│
│  (Publisher)    │                │     (Hub)       │                │   (Web Client)  │
└─────────────────┘                └─────────────────┘                └─────────────────┘
                                           │                                     │
                                           │ SignalR                             │
                                           ▼                                     │
                                   ┌─────────────────┐                          │
                                   │ SignalRClientApp│                          │
                                   │ (Console Client)│                          │
                                   └─────────────────┘                          │
                                                                                 │
                                   ┌─────────────────┐                          │
                                   │   Any Other     │ ◄────────────────────────┘
                                   │   SignalR       │        Real-time Updates
                                   │   Clients       │
                                   └─────────────────┘
```

## Future Enhancements

- Add authentication and authorization
- Implement score persistence (database)
- Create admin panel for user management
- Add support for more sports (Basketball, Tennis, etc.)
- Implement user subscriptions (specific teams/matches)
- Add mobile app clients (Xamarin/MAUI)
- Real-time statistics and analytics
- Score history and replay functionality
- Push notifications
- Multi-language support
- Score prediction and betting integration

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## License

This project is licensed under the MIT License.
