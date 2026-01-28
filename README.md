# Travel Agent

An intelligent travel agent built with Microsoft 365 Agents Toolkit and .NET 9.0 that provides comprehensive travel assistance within Microsoft Teams.

![Sample response from agent](./assets/sampleResponse.png)

## Features

- **AI-Powered Assistance**: Natural language processing using Azure OpenAI
- **Policy Compliance**: Accesses company travel documents via Microsoft 365 Retrieval API
- **Flight Search**: Integrates with flight search tools using Model Context Protocol (MCP)
- **Teams Integration**: Works seamlessly within Microsoft Teams

## Quick Start

📚 **[Complete Setup Guide](./docs/SETUP.md)** - Detailed instructions for getting started

### Prerequisites

- .NET 9.0 SDK
- Visual Studio 2026 with Microsoft 365 Agents Toolkit
- Microsoft 365 tenant with admin permissions
- Azure OpenAI resource

### Run Locally

1. Configure Azure OpenAI credentials in `env/.env.local.user`
2. Upload sample documents to OneDrive for Business
3. Configure the Retrieval Plugin with your document path
4. Press F5 in Visual Studio to start debugging

[See detailed setup instructions →](./docs/SETUP.md)

## Documentation

- **[Setup Guide](./docs/SETUP.md)** - Complete setup and configuration instructions
- **[Architecture](./docs/ARCHITECTURE.md)** - System architecture and technical details
- **[Contributing](./docs/CONTRIBUTING.md)** - How to contribute to this project

## Project Structure

```
travel-agent/
├── TravelAgent/              # Main bot application
├── Flights.Api/             # Flight search API with MCP support
├── M365Agent/               # Microsoft 365 Agents Toolkit configuration
└── TravelAgent.AppHost/     # .NET Aspire orchestration
```

## Resources

- [Microsoft 365 Agents SDK](https://github.com/microsoft/Agents)
- [Microsoft 365 Agents Toolkit Documentation](https://docs.microsoft.com/microsoftteams/platform/toolkit/teams-toolkit-fundamentals)
- [Model Context Protocol (MCP)](https://modelcontextprotocol.io/)

## Version History

|Date| Author| Comments|
|---|---|---|
|Oct 31, 2025| qinzhouxu | Initial release with .NET 9.0 support and Microsoft 365 Agents SDK|

## Feedback

We appreciate your feedback! Please report issues following the [Supporting Guide](https://github.com/OfficeDev/TeamsFx-Samples/blob/dev/SUPPORT.md).
