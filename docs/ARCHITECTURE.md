# Travel Agent Architecture

This document provides a comprehensive overview of the Travel Agent system architecture, including component interactions, data flow, and technology stack.

## System Overview

The Travel Agent is an intelligent Microsoft 365 agent that helps users with travel-related queries by:
- Answering questions about company travel policies
- Searching for flights
- Providing policy-compliant travel recommendations

The system integrates multiple technologies and services to deliver a seamless conversational experience within Microsoft Teams.

## Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                        Microsoft Teams                          │
│                     (User Interface)                            │
└────────────────────────┬────────────────────────────────────────┘
                         │
                         │ Bot Framework Protocol
                         │
┌────────────────────────▼────────────────────────────────────────┐
│                     TravelAgent                                 │
│                 (Main Bot Application)                          │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │              TravelAgentBot.cs                           │  │
│  │  - Message routing                                       │  │
│  │  - Conversation management                               │  │
│  │  - Authentication handling                               │  │
│  └─────────────┬────────────────────────────────────────────┘  │
│                │                                                │
│  ┌─────────────▼────────────────────────────────────────────┐  │
│  │            TravelAgent.cs (AI Agent)                     │  │
│  │  - Agent orchestration                                   │  │
│  │  - Tool initialization and coordination                  │  │
│  │  - Chat history management                               │  │
│  └───┬──────────────────────┬───────────────────────────────┘  │
│      │                      │                                   │
└──────┼──────────────────────┼───────────────────────────────────┘
       │                      │
       │                      │
   ┌───▼──────────────┐  ┌────▼─────────────────────┐
   │ RetrievalPlugin  │  │  MCP Client              │
   │                  │  │  (Flight Search)         │
   └───┬──────────────┘  └────┬─────────────────────┘
       │                      │
       │                      │ HTTP/MCP Protocol
       │                      │
┌──────▼──────────────────────▼──────────────────────────────────┐
│               External Services                                │
│  ┌─────────────────────┐    ┌───────────────────────────────┐ │
│  │  Microsoft Graph    │    │      Flights.Api              │ │
│  │  Retrieval API      │    │   (MCP Server)                │ │
│  │  (SharePoint/       │    │                               │ │
│  │   OneDrive)         │    │  ┌──────────────────────────┐ │ │
│  └─────────────────────┘    │  │  FlightTools.cs          │ │ │
│                             │  │  - Search flights        │ │ │
│                             │  │  - Get flight details    │ │ │
│                             │  │  - List airports         │ │ │
│                             │  └──────────┬───────────────┘ │ │
│                             │             │                 │ │
│                             │  ┌──────────▼───────────────┐ │ │
│                             │  │  FlightService.cs        │ │ │
│                             │  │  - Mock flight data      │ │ │
│                             │  │  - Search/filter logic   │ │ │
│                             │  └──────────────────────────┘ │ │
│                             └───────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────┘
                             │
                             │
                    ┌────────▼────────┐
                    │  Azure OpenAI   │
                    │  (LLM Service)  │
                    └─────────────────┘
```

## Component Descriptions

### 1. TravelAgent (Main Application)

**Location:** `/TravelAgent`

The main bot application that handles all conversation logic and integrates with Microsoft Teams.

#### Key Files:
- **TravelAgentBot.cs**: Entry point for all bot activities
  - Handles incoming messages
  - Manages conversation state
  - Coordinates streaming responses
  - Handles user authentication

- **TravelAgent.cs**: The AI agent that processes user requests
  - Initializes and manages AI tools
  - Coordinates between different data sources
  - Maintains conversation context
  - Invokes Azure OpenAI for natural language understanding

#### Configuration:
- **appsettings.json**: Application settings
- **Config.cs**: Configuration model
- **env/.env.local.user**: Local development settings (Azure OpenAI credentials)

### 2. Retrieval Plugin

**Location:** `/TravelAgent/Bot/Plugins/RetrievalPlugin.cs`

Integrates with Microsoft 365 Copilot Retrieval API to access company documents.

#### Responsibilities:
- Authenticate with Microsoft Graph
- Query company travel policy documents
- Return relevant excerpts with source links
- Handle errors and exceptions

#### Data Sources:
- **SharePoint**: Company document libraries
- **OneDrive for Business**: User-specific document folders

#### Configuration Requirements:
Users must configure:
- `dataSource`: "sharePoint" or "oneDriveBusiness"
- `filterExpression`: Path to document location
- Document upload location (see [SETUP.md](SETUP.md) for setup)

### 3. Flights.Api (MCP Server)

**Location:** `/Flights.Api`

A standalone API that provides flight search capabilities using the Model Context Protocol (MCP).

#### Key Files:
- **Program.cs**: API setup and endpoint configuration
- **FlightTools.cs**: MCP tool implementations
- **FlightService.cs**: Business logic for flight search
- **Models/Flight.cs**: Flight data model

#### MCP Tools Exposed:
1. **SearchFlights**: Search for flights by origin, destination, and date
2. **GetFlightDetails**: Get detailed information about a specific flight
3. **GetAirportsOrigins**: List all available departure airports
4. **GetAirportsDestinations**: List all available destination airports

#### Endpoints:
- `POST /mcp`: MCP protocol endpoint (HTTP Streamable)
- `GET /flights/search`: REST API for flight search
- `GET /flights/{flightNumber}`: REST API for flight details
- `GET /flights/airports/origins`: REST API for origins
- `GET /flights/airports/destinations`: REST API for destinations

### 4. M365Agent

**Location:** `/M365Agent`

Contains Microsoft 365 Agents Toolkit configuration and deployment manifests.

#### Key Files:
- **m365agents.yml**: Main configuration for provisioning and deployment
- **m365agents.local.yml**: Local development configuration
- **appPackage/**: Teams app manifest and assets
- **infra/**: Infrastructure as code for Azure resources
- **env/**: Environment-specific configuration files

### 5. TravelAgent.AppHost

**Location:** `/TravelAgent.AppHost`

.NET Aspire AppHost for orchestrating local development with multiple services.

#### Responsibilities:
- Start and manage Flights.Api
- Start and manage TravelAgent
- Configure service-to-service communication
- Set up development tunnel for Teams

## Data Flow

### User Query Processing Flow

1. **User sends message in Teams**
   - User types a question about travel or flights
   - Message is sent via Bot Framework to TravelAgent

2. **TravelAgentBot receives message**
   - Authenticates user with Microsoft Graph
   - Retrieves conversation history
   - Initializes streaming response

3. **TravelAgent processes request**
   - Creates AI agent with instructions
   - Initializes tools (Retrieval Plugin + MCP tools)
   - Sends message to Azure OpenAI

4. **Azure OpenAI determines intent**
   - Analyzes user intent
   - Decides which tools to invoke
   - May invoke multiple tools in sequence

5. **Tool invocation** (conditional based on query):
   
   **For policy questions:**
   - RetrievalPlugin queries Microsoft Graph Retrieval API
   - Retrieves relevant document excerpts
   - Returns excerpts with source links

   **For flight searches:**
   - MCP Client connects to Flights.Api
   - Invokes SearchFlights tool
   - FlightService filters mock flight data
   - Returns matching flights

6. **Response generation**
   - Azure OpenAI synthesizes tool results
   - Generates natural language response
   - Includes policy excerpts and flight options

7. **Response streaming**
   - TravelAgentBot streams response to user
   - Updates appear progressively in Teams
   - Conversation ends when streaming completes

## Technology Stack

### Frontend
- **Microsoft Teams**: User interface and chat platform

### Backend Services
- **.NET 9.0**: Runtime environment
- **ASP.NET Core**: Web framework
- **Microsoft Agents SDK**: Bot framework for Teams

### AI & Intelligence
- **Azure OpenAI**: Large language model for natural language processing
- **Microsoft Extensions.AI**: Abstraction layer for AI services
- **Agent Framework**: Orchestration of AI agents and tools

### Data Sources
- **Microsoft Graph API**: Access to SharePoint/OneDrive documents
- **Microsoft 365 Retrieval API**: Semantic search over company documents
- **Mock Flight Data**: In-memory flight database (can be replaced with real APIs)

### Protocols & Standards
- **MCP (Model Context Protocol)**: Standardized protocol for tool invocation
- **Bot Framework Protocol**: Communication with Teams
- **HTTP/REST**: API communication

### Development Tools
- **Visual Studio 2026**: IDE
- **Microsoft 365 Agents Toolkit**: Development and deployment tools
- **.NET Aspire**: Local development orchestration
- **Dev Tunnels**: Local debugging with Teams

## Authentication & Authorization

### Bot Authentication
- **Bot Framework Token Service**: Validates incoming messages from Teams
- **Azure AD App Registration**: Identity for the bot application

### User Authentication
- **OAuth 2.0**: Single Sign-On with Microsoft 365
- **Microsoft Graph Scopes**: 
  - `Files.Read.All`: Read access to documents
  - Additional scopes as configured in manifest

### API Authentication
- **Service-to-service**: Internal communication uses connection strings
- **MCP Client**: Currently no authentication (can be added for production)

## Deployment Architecture

### Local Development
```
Developer Machine
├── Visual Studio 2026
├── .NET Aspire AppHost
│   ├── Flights.Api (http://localhost:5000)
│   └── TravelAgent (http://localhost:5001)
└── Dev Tunnel
    └── Public URL → TravelAgent
```

### Azure Deployment
```
Azure Subscription
├── Resource Group
│   ├── App Service (TravelAgent)
│   ├── App Service (Flights.Api)
│   ├── Azure OpenAI Service
│   ├── Bot Service Registration
│   └── Application Insights (optional)
└── Microsoft Entra ID
    └── App Registration
```

## Extension Points

### Adding New Tools/Plugins

1. **Create Plugin Class**
   - Implement tool methods with `[Description]` attributes
   - Add to `TravelAgent.InitializeToolsAsync()`

2. **Add MCP Tools**
   - Extend `FlightTools.cs` with new methods
   - Mark with `[McpServerTool]` attribute
   - Tools automatically exposed via MCP protocol

3. **Integrate External APIs**
   - Replace mock data in `FlightService.cs`
   - Add API clients to dependency injection
   - Handle authentication and error cases

### Customizing Agent Behavior

- **Agent Instructions**: Edit `AgentInstructions` in `TravelAgent.cs`
- **Conversation Flow**: Modify `TravelAgentBot.cs` message handlers
- **Tool Selection**: Update instructions to guide tool usage
- **Response Format**: Adjust instructions for output formatting

## Security Considerations

1. **Secrets Management**
   - Azure OpenAI keys in environment variables
   - Never commit secrets to source control
   - Use Azure Key Vault for production

2. **Data Access**
   - User-level permissions enforced by Microsoft Graph
   - Documents accessible only to authenticated users
   - Retrieval API respects SharePoint permissions

3. **Input Validation**
   - Bot Framework validates message source
   - Azure AD validates user identity
   - Tools validate input parameters

4. **Error Handling**
   - Graceful degradation when tools fail
   - No sensitive data in error messages
   - Logging for diagnostics

## Performance Considerations

1. **Caching**
   - Consider caching flight data for frequently searched routes
   - Cache document retrieval results (respecting TTL)

2. **Concurrency**
   - MCP client supports parallel tool invocations
   - Azure OpenAI handles concurrent requests

3. **Scalability**
   - Stateless bot design enables horizontal scaling
   - Use distributed storage (Azure Blob) instead of MemoryStorage for production
   - Consider Azure SignalR for high-volume scenarios

## Monitoring & Diagnostics

### Logging
- **Console Logging**: Development diagnostics
- **Application Insights**: Production telemetry (when enabled)
- **MCP Tool Logging**: Tracks tool invocations

### Metrics to Monitor
- Message processing latency
- Tool invocation success rate
- Azure OpenAI token usage
- API error rates

## Future Enhancements

1. **Real Flight APIs**: Replace mock data with actual airline APIs
2. **Booking Integration**: Add ability to book flights directly
3. **Multi-turn Conversations**: Maintain complex travel planning contexts
4. **Proactive Notifications**: Alert users about flight changes
5. **Expense Integration**: Link with expense reporting systems
6. **Hotel & Car Rental**: Add additional travel services

## References

- [Microsoft 365 Agents SDK](https://github.com/microsoft/Agents)
- [Model Context Protocol (MCP)](https://modelcontextprotocol.io/)
- [Microsoft Graph Retrieval API](https://learn.microsoft.com/microsoft-365-copilot/extensibility/api/ai-services/retrieval/copilotroot-retrieval)
- [Azure OpenAI Service](https://learn.microsoft.com/azure/ai-services/openai/)
- [.NET Aspire](https://learn.microsoft.com/dotnet/aspire/)
