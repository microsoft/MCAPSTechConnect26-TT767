# Contributing to Travel Agent

Thank you for your interest in contributing to the Travel Agent project! This document provides guidelines and instructions for contributing to this repository.

## Table of Contents

- [Code of Conduct](#code-of-conduct)
- [Getting Started](#getting-started)
- [Development Workflow](#development-workflow)
- [Coding Standards](#coding-standards)
- [Testing Guidelines](#testing-guidelines)
- [Pull Request Process](#pull-request-process)
- [Project Structure](#project-structure)
- [Reporting Issues](#reporting-issues)

## Code of Conduct

This project follows the [Microsoft Open Source Code of Conduct](https://opensource.microsoft.com/codeofconduct/). By participating, you are expected to uphold this code.

## Getting Started

### Prerequisites

Before you begin, ensure you have the following installed:

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Visual Studio 2026](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)
- [Microsoft 365 Agents Toolkit for Visual Studio](https://aka.ms/teams-toolkit-vs)
- A Microsoft 365 tenant with administrative permissions
- Azure subscription with Azure OpenAI access

### Setting Up Your Development Environment

1. **Fork and Clone the Repository**
   ```bash
   git clone https://github.com/YOUR-USERNAME/travel-agent.git
   cd travel-agent
   ```

2. **Configure Environment Variables**
   
   Create or update `TravelAgent/env/.env.local.user`:
   ```env
   SECRET_AZURE_OPENAI_API_KEY="your-azure-openai-api-key"
   AZURE_OPENAI_ENDPOINT="your-azure-openai-endpoint"
   AZURE_OPENAI_DEPLOYMENT_NAME="your-deployment-name"
   ```

3. **Upload Sample Documents**
   
   Upload the documents from `TravelAgent/SampleDocuments/` to your OneDrive for Business or SharePoint site.

4. **Configure Retrieval Plugin**
   
   Update the `dataSource` and `filterExpression` in `TravelAgent/Bot/Plugins/RetrievalPlugin.cs` to match your document location.

5. **Build the Solution**
   ```bash
   dotnet build
   ```

6. **Run the Application**
   
   In Visual Studio:
   - Set the startup project to **Microsoft Teams (browser)**
   - Press F5 to start debugging

## Development Workflow

### Branch Strategy

- `main`: Production-ready code
- `dev` (if exists): Integration branch for features
- Feature branches: `feature/your-feature-name`
- Bug fixes: `fix/bug-description`

### Making Changes

1. **Create a Feature Branch**
   ```bash
   git checkout -b feature/your-feature-name
   ```

2. **Make Your Changes**
   - Follow the coding standards (see below)
   - Add or update tests as needed
   - Update documentation if required

3. **Test Your Changes**
   - Run the application locally
   - Test all affected functionality
   - Ensure existing functionality isn't broken

4. **Commit Your Changes**
   ```bash
   git add .
   git commit -m "Brief description of your changes"
   ```
   
   Follow conventional commit format:
   - `feat:` for new features
   - `fix:` for bug fixes
   - `docs:` for documentation changes
   - `refactor:` for code refactoring
   - `test:` for test additions or modifications
   - `chore:` for maintenance tasks

5. **Push to Your Fork**
   ```bash
   git push origin feature/your-feature-name
   ```

## Coding Standards

### C# Guidelines

Follow the [Microsoft C# Coding Conventions](https://learn.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions).

#### Key Points:

1. **Naming Conventions**
   - Use PascalCase for class names, method names, and public properties
   - Use camelCase for local variables and parameters
   - Use _camelCase for private fields
   - Use descriptive names that convey intent

   ```csharp
   // Good
   public class FlightService
   {
       private readonly ILogger<FlightService> _logger;
       
       public async Task<Flight> SearchFlightsAsync(string origin, string destination)
       {
           var searchResults = await PerformSearchAsync(origin, destination);
           return searchResults;
       }
   }
   ```

2. **Documentation**
   - Add XML documentation comments to all public classes and methods
   - Include `<summary>`, `<param>`, and `<returns>` tags
   - Document complex logic with inline comments

   ```csharp
   /// <summary>
   /// Searches for available flights based on the provided criteria.
   /// </summary>
   /// <param name="request">The flight search request containing origin, destination, and date</param>
   /// <returns>A collection of matching flights</returns>
   public IEnumerable<Flight> SearchFlights(FlightSearchRequest request)
   {
       // Implementation
   }
   ```

3. **Error Handling**
   - Use try-catch blocks for operations that may fail
   - Log errors appropriately
   - Provide meaningful error messages to users
   - Don't expose sensitive information in error messages

   ```csharp
   try
   {
       var result = await ExternalApiCall();
       return result;
   }
   catch (HttpRequestException ex)
   {
       _logger.LogError(ex, "Failed to retrieve data from external API");
       return "Sorry, I couldn't retrieve that information at the moment.";
   }
   ```

4. **Async/Await**
   - Use async/await for I/O-bound operations
   - Always pass CancellationToken when available
   - Suffix async methods with "Async"

5. **Dependency Injection**
   - Use constructor injection for dependencies
   - Register services in Program.cs
   - Prefer interfaces over concrete implementations

### Code Organization

- Keep classes focused on a single responsibility
- Place related classes in appropriate namespaces
- Keep methods short and focused (ideally < 30 lines)
- Extract complex logic into private helper methods

### File Structure

```
TravelAgent/
├── Bot/
│   ├── Agents/          # AI agent implementations
│   ├── Plugins/         # Tool plugins
│   └── TravelAgentBot.cs
├── SampleDocuments/     # Sample policy documents
└── Program.cs

Flights.Api/
├── Mcp/                 # MCP tool implementations
├── Models/              # Data models
├── Services/            # Business logic
└── Program.cs
```

## Testing Guidelines

### Testing Strategy

While this project doesn't currently have a comprehensive test suite, contributions that add tests are highly valued.

### If Adding Tests

1. **Unit Tests**
   - Test individual components in isolation
   - Mock external dependencies
   - Use xUnit or NUnit framework
   - Aim for high code coverage of business logic

2. **Integration Tests**
   - Test component interactions
   - Use WebApplicationFactory for API tests
   - Test MCP tool functionality

3. **Manual Testing**
   - Test in Microsoft Teams locally
   - Verify all conversation flows
   - Test with various user queries
   - Verify error handling

### Testing Checklist Before Submitting PR

- [ ] Code builds without errors or warnings
- [ ] Application runs locally without issues
- [ ] All existing functionality works as expected
- [ ] New features work as intended
- [ ] Error cases are handled gracefully
- [ ] Documentation is updated if needed

## Pull Request Process

### Before Submitting

1. Ensure your code follows the coding standards
2. Update documentation (../README.md, ARCHITECTURE.md, SETUP.md, etc.) if needed
3. Test your changes thoroughly
4. Rebase on the latest main branch
5. Resolve any merge conflicts

### Submitting a Pull Request

1. **Create a Pull Request**
   - Go to the original repository on GitHub
   - Click "New Pull Request"
   - Select your fork and branch
   - Click "Create Pull Request"

2. **Fill Out the PR Template**
   - Provide a clear title
   - Describe what changes you made and why
   - Reference any related issues (e.g., "Fixes #123")
   - Add screenshots if UI changes are involved
   - List any breaking changes

3. **PR Review Process**
   - Maintainers will review your code
   - Address any feedback or requested changes
   - Keep the PR updated with the main branch
   - Be patient and respectful during the review

4. **After Approval**
   - Maintainers will merge your PR
   - You can delete your feature branch
   - Celebrate your contribution! 🎉

### PR Checklist

- [ ] Code follows the project's coding standards
- [ ] Documentation has been updated
- [ ] Changes have been tested locally
- [ ] Commit messages are clear and descriptive
- [ ] PR description explains the changes
- [ ] No merge conflicts with main branch

## Project Structure

Understanding the project structure will help you navigate the codebase:

- **TravelAgent/**: Main bot application
  - **Bot/Agents/**: AI agent orchestration
  - **Bot/Plugins/**: Tool plugins (Retrieval, etc.)
  - **SampleDocuments/**: Example travel policy documents

- **Flights.Api/**: Flight search API with MCP support
  - **Mcp/**: MCP tool implementations
  - **Services/**: Business logic for flight operations
  - **Models/**: Data models

- **M365Agent/**: Microsoft 365 Agents Toolkit configuration
  - **appPackage/**: Teams app manifest
  - **env/**: Environment configurations
  - **m365agents.yml**: Deployment configuration

- **TravelAgent.AppHost/**: .NET Aspire orchestration

See [ARCHITECTURE.md](ARCHITECTURE.md) for detailed architecture documentation.

## Reporting Issues

### Bug Reports

If you find a bug, please create an issue with the following information:

1. **Title**: Clear, concise description of the bug
2. **Description**: 
   - Steps to reproduce
   - Expected behavior
   - Actual behavior
   - Screenshots (if applicable)
3. **Environment**:
   - .NET version
   - Visual Studio version
   - Operating system
   - Microsoft 365 tenant type (if relevant)
4. **Logs**: Any relevant error messages or logs

### Feature Requests

For feature requests, please include:

1. **Title**: Brief description of the feature
2. **Use Case**: Why this feature would be valuable
3. **Proposed Solution**: How you envision it working
4. **Alternatives**: Any alternative approaches you've considered

### Questions

For questions:
- Check existing documentation first
- Search existing issues to see if your question has been answered
- Create a new issue with the "question" label

## Additional Resources

- [Microsoft 365 Agents SDK Documentation](https://github.com/microsoft/Agents)
- [Microsoft 365 Agents Toolkit Documentation](https://docs.microsoft.com/microsoftteams/platform/toolkit/teams-toolkit-fundamentals)
- [Model Context Protocol Specification](https://modelcontextprotocol.io/)
- [Azure OpenAI Service Documentation](https://learn.microsoft.com/azure/ai-services/openai/)
- [Microsoft Graph API Documentation](https://learn.microsoft.com/graph/)

## Getting Help

If you need help or have questions:

1. Review the [README.md](../README.md), [SETUP.md](SETUP.md), and [ARCHITECTURE.md](ARCHITECTURE.md)
2. Check existing [issues](https://github.com/qmatteoq/travel-agent/issues)
3. Create a new issue with your question
4. Refer to the [Supporting Guide](https://github.com/OfficeDev/TeamsFx-Samples/blob/dev/SUPPORT.md)

## Recognition

Contributors will be recognized in:
- The project's main README (if significant contributions)
- GitHub's contributor list
- Release notes (for features/fixes in specific releases)

Thank you for contributing to Travel Agent! Your efforts help make this project better for everyone.
