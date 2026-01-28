# Travel Agent

An intelligent travel assistant built with **Microsoft 365 Agents Toolkit** and **.NET 10** that provides comprehensive travel assistance within Microsoft Teams. This agent leverages Azure OpenAI for natural language understanding, Microsoft 365 Retrieval API for company policy access, and Model Context Protocol (MCP) for flight search capabilities.

![Sample response from agent](./assets/sampleResponse.png)

---

## 🌟 Features

| Feature | Description |
|---------|-------------|
| **AI-Powered Assistance** | Natural language processing using Azure OpenAI for intelligent conversations |
| **Policy Compliance** | Accesses company travel documents via Microsoft 365 Copilot Retrieval API |
| **Flight Search** | Real-time flight search using Model Context Protocol (MCP) integration |
| **Teams Integration** | Seamless experience within Microsoft Teams and Microsoft 365 Copilot |
| **Streaming Responses** | Real-time response streaming for better user experience |

---

## 🏗️ Architecture Overview

The Travel Agent solution is composed of multiple interconnected components:

```
┌─────────────────────────────────────────────────────────────────┐
│                     Microsoft Teams                             │
└────────────────────────┬────────────────────────────────────────┘
                         │ Bot Framework Protocol
┌────────────────────────▼────────────────────────────────────────┐
│                     TravelAgent                                 │
│  ┌────────────────┐  ┌─────────────────┐  ┌──────────────────┐ │
│  │ TravelAgentBot │──│   TravelAgent   │──│ RetrievalPlugin  │ │
│  │   (Entry)      │  │   (AI Agent)    │  │ (M365 Docs)      │ │
│  └────────────────┘  └────────┬────────┘  └──────────────────┘ │
└───────────────────────────────┼─────────────────────────────────┘
                                │ MCP Protocol
┌───────────────────────────────▼─────────────────────────────────┐
│                      Flights.Api (MCP Server)                   │
│  ┌──────────────┐  ┌────────────────┐  ┌─────────────────────┐ │
│  │ FlightTools  │──│ FlightService  │──│ Mock Flight Data    │ │
│  └──────────────┘  └────────────────┘  └─────────────────────┘ │
└─────────────────────────────────────────────────────────────────┘
         │                                           │
         ▼                                           ▼
   Azure OpenAI                              Microsoft Graph
   (LLM Service)                           (Retrieval API)
```

---

## 📦 Solution Components

### 1. **TravelAgent** - Main Bot Application
The core bot application that handles conversation logic and AI orchestration.

| Component | Purpose |
|-----------|---------|
| [TravelAgentBot.cs](TravelAgent/Bot/TravelAgentBot.cs) | Entry point for bot activities, message routing, authentication |
| [TravelAgent.cs](TravelAgent/Bot/Agents/TravelAgent.cs) | AI agent orchestration, tool coordination, chat history management |
| [RetrievalPlugin.cs](TravelAgent/Bot/Plugins/RetrievalPlugin.cs) | Microsoft 365 Copilot Retrieval API integration for policy documents |
| [DateTimePlugin.cs](TravelAgent/Bot/Plugins/DateTimePlugin.cs) | Handles relative date expressions (e.g., "next week", "tomorrow") |

**Key Technologies:**
- Microsoft.Agents.AI SDK
- Azure.AI.OpenAI
- Microsoft.Extensions.AI
- ModelContextProtocol Client

### 2. **Flights.Api** - Flight Search MCP Server
A standalone API providing flight search capabilities via Model Context Protocol (MCP).

| Component | Purpose |
|-----------|---------|
| [FlightTools.cs](Flights.Api/Mcp/FlightTools.cs) | MCP tool definitions for flight operations |
| [FlightService.cs](Flights.Api/Services/FlightService.cs) | Business logic for flight search and filtering |
| [flights.json](Flights.Api/MockData/flights.json) | Mock flight data for development/demo |

**MCP Tools Exposed:**
- `SearchFlights` - Search flights by origin, destination, date
- `GetFlightDetails` - Get detailed flight information
- `GetAirportsOrigins` - List available departure airports
- `GetAirportsDestinations` - List available destination airports

### 3. **TravelAgent.AppHost** - .NET Aspire Orchestration
Orchestrates all services using .NET Aspire for local development.

```csharp
var api = builder.AddProject<Projects.Flights_Api>("flights-api");
var agent = builder.AddProject<Projects.TravelAgent>("travelagent")
    .WithReference(api);
builder.AddDevTunnel("agent").WithReference(agent).WithAnonymousAccess();
```

### 4. **M365Agent** - Microsoft 365 Agents Toolkit Configuration
Contains Microsoft 365 app configuration, manifest, and deployment settings.

| File | Purpose |
|------|---------|
| [manifest.json](M365Agent/appPackage/manifest.json) | Teams app manifest |
| [m365agents.yml](M365Agent/m365agents.yml) | Agents Toolkit project configuration |
| [azure.bicep](M365Agent/infra/azure.bicep) | Azure infrastructure as code |

---

## 🛠️ Technology Stack

| Layer | Technology |
|-------|------------|
| **Runtime** | .NET 10 |
| **AI/LLM** | Azure OpenAI (GPT-4) |
| **Bot Framework** | Microsoft.Agents SDK |
| **Tool Protocol** | Model Context Protocol (MCP) 0.4.0 |
| **Document Retrieval** | Microsoft 365 Copilot Retrieval API |
| **Identity** | Azure Identity (DefaultAzureCredential) |
| **Orchestration** | .NET Aspire |
| **IDE** | Visual Studio 2026 with Microsoft 365 Agents Toolkit |

---

## 🚀 Quick Start

📚 **[Complete Setup Guide](./docs/SETUP.md)** - Detailed instructions for getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Visual Studio 2026](https://visualstudio.microsoft.com/) with Microsoft 365 Agents Toolkit
- Microsoft 365 tenant with admin permissions
- [Azure OpenAI resource](https://aka.ms/oai/access)
- Azure subscription

### Run Locally

1. **Configure Azure OpenAI** - Update credentials in `env/.env.local.user`:
   ```env
   SECRET_AZURE_OPENAI_API_KEY="<your-key>"
   AZURE_OPENAI_ENDPOINT="<your-endpoint>"
   AZURE_OPENAI_DEPLOYMENT_NAME="<your-deployment>"
   ```

2. **Upload Sample Documents** - Upload files from `TravelAgent/SampleDocuments` to OneDrive for Business

3. **Configure Retrieval Plugin** - Update [RetrievalPlugin.cs](TravelAgent/Bot/Plugins/RetrievalPlugin.cs) with your document path

4. **Start Debugging** - Press **F5** in Visual Studio to launch the app

➡️ [See detailed setup instructions](./docs/SETUP.md)

---

## 📁 Project Structure

```
MCAPSTechConnect26-TT767/
├── TravelAgent/                    # 🤖 Main bot application
│   ├── Bot/
│   │   ├── Agents/                 # AI agent implementations
│   │   ├── Plugins/                # Tool plugins (Retrieval, DateTime)
│   │   └── TravelAgentBot.cs       # Bot entry point
│   ├── SampleDocuments/            # Sample travel policy documents
│   ├── Program.cs                  # Application startup
│   └── appsettings.json            # Configuration
│
├── Flights.Api/                    # ✈️ Flight search MCP server
│   ├── Mcp/                        # MCP tool definitions
│   ├── Services/                   # Business logic
│   ├── Models/                     # Data models
│   └── MockData/                   # Sample flight data
│
├── TravelAgent.AppHost/            # 🎯 .NET Aspire orchestration
│   └── AppHost.cs                  # Service composition
│
├── TravelAgent.ServiceDefaults/    # 📦 Shared service configurations
│   └── Extensions.cs               # Common service extensions
│
├── M365Agent/                      # 📋 M365 Agents Toolkit config
│   ├── appPackage/                 # Teams app manifest
│   ├── infra/                      # Azure Bicep templates
│   └── env/                        # Environment configurations
│
└── docs/                           # 📚 Documentation
    ├── SETUP.md                    # Setup instructions
    ├── ARCHITECTURE.md             # Technical architecture
    └── CONTRIBUTING.md             # Contribution guidelines
```

---

## 📖 Documentation

| Document | Description |
|----------|-------------|
| [Setup Guide](./docs/SETUP.md) | Complete setup and configuration instructions |
| [Architecture](./docs/ARCHITECTURE.md) | System architecture and technical details |
| [Contributing](./docs/CONTRIBUTING.md) | How to contribute to this project |
| [MCP README](./Flights.Api/MCP_README.md) | Model Context Protocol integration details |

---

## 💡 How It Works

1. **User sends a message** in Microsoft Teams
2. **TravelAgentBot** receives the message via Bot Framework
3. **TravelAgent** (AI Agent) processes the request:
   - For **policy questions**: Uses `RetrievalPlugin` to search Microsoft 365 documents
   - For **flight searches**: Connects to `Flights.Api` via MCP protocol
   - For **date handling**: Uses `DateTimePlugin` to resolve relative dates
4. **Azure OpenAI** generates intelligent responses based on context
5. **Response streams** back to the user in real-time

---

## 🔧 Configuration

### Environment Variables

| Variable | Description |
|----------|-------------|
| `AZURE_OPENAI_ENDPOINT` | Azure OpenAI service endpoint |
| `AZURE_OPENAI_DEPLOYMENT_NAME` | Model deployment name (e.g., gpt-4) |
| `SECRET_AZURE_OPENAI_API_KEY` | Azure OpenAI API key |
| `BOT_ID` | Bot registration ID |
| `BOT_ENDPOINT` | Bot messaging endpoint URL |

### MCP Configuration

The Flights API exposes MCP tools at the `/mcp` endpoint. The TravelAgent connects automatically via configuration in `appsettings.json`.

---

## 🤝 Contributing

We welcome contributions! Please see our [Contributing Guide](./docs/CONTRIBUTING.md) for details.

---

## 📜 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 📚 Resources

- [Microsoft 365 Agents SDK](https://github.com/microsoft/Agents) - Official Microsoft Agents SDK
- [Microsoft 365 Agents Toolkit](https://learn.microsoft.com/microsoftteams/platform/toolkit/teams-toolkit-fundamentals) - Development toolkit documentation
- [Model Context Protocol (MCP)](https://modelcontextprotocol.io/) - MCP specification and tools
- [Azure OpenAI Service](https://learn.microsoft.com/azure/ai-services/openai/) - Azure OpenAI documentation
- [Microsoft Graph Retrieval API](https://learn.microsoft.com/microsoft-365-copilot/extensibility/api/ai-services/retrieval/) - Document retrieval API
- [.NET Aspire](https://learn.microsoft.com/dotnet/aspire/) - Cloud-native .NET orchestration



