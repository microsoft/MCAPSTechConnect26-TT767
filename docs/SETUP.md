# Setup Guide

This guide provides detailed instructions for setting up and running the Travel Agent application.

## Prerequisites

Before you begin, ensure you have the following:

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Visual Studio 2026](https://visualstudio.microsoft.com/)
- [Microsoft 365 Agents Toolkit for Visual Studio](https://aka.ms/teams-toolkit-vs)
- A Microsoft 365 tenant with administrative permissions to:
  - Create Azure Active Directory applications
  - Grant admin consent for API permissions
  - Upload files to SharePoint or OneDrive for Business
- **Azure OpenAI resource**: [Access Azure OpenAI](https://aka.ms/oai/access)
- **Azure subscription**: Active subscription with appropriate permissions

## Running the App Locally

### Step 1: Configure Azure OpenAI Settings

1. Open the project in Visual Studio 2026
2. Update your Azure OpenAI configuration in the `env/.env.local.user` file:

```env
SECRET_AZURE_OPENAI_API_KEY="<your-azure-openai-api-key>"
AZURE_OPENAI_ENDPOINT="<your-azure-openai-endpoint>"
AZURE_OPENAI_DEPLOYMENT_NAME="<your-azure-openai-deployment-name>"
```

### Step 2: Upload Sample Documents

1. Navigate to the `TravelAgent/SampleDocuments` folder
2. Upload all sample documents to your **OneDrive for Business** following the steps in the ["Prepare the grounding data"](https://learn.microsoft.com/en-us/training/modules/copilot-declarative-agents-build-your-first/5-exercise-custom-knowledge) section of the tutorial
3. Documents uploaded to OneDrive for Business are available instantly for the Microsoft 365 Retrieval API

> **Note**: SharePoint is also an option for document storage, but it requires several hours for document indexing to complete. If you choose SharePoint, expect significant delays before the documents become available for retrieval. OneDrive for Business is recommended for immediate availability.

### Step 3: Configure Retrieval Plugin

1. Open `TravelAgent/Bot/Plugins/RetrievalPlugin.cs`
2. Review the [Retrieval API documentation](https://learn.microsoft.com/microsoft-365-copilot/extensibility/api/ai-services/retrieval/copilotroot-retrieval)
3. Replace the `DataSource` and `FilterExpression` with your actual configuration. Example values are as below:
   - For **OneDrive for Business** (recommended):
     - `DataSource`: `RetrievalDataSource.OneDriveBusiness`
     - `FilterExpression`: `"(path:\"https://{tenant}-my.sharepoint.com/personal/{user}/Documents/{foldername}\")"`
   - For **SharePoint**:
     - `DataSource`: `RetrievalDataSource.SharePoint`
     - `FilterExpression`: `"(path:\"https://{tenant}.sharepoint.com/\")"`

### Step 4: Set Up Development Tunnel

1. In Visual Studio, open the debug dropdown menu
2. Select **Dev Tunnels** > **Create A Tunnel**
3. Set authentication type to **Public**, or select an existing public dev tunnel

### Step 5: Configure Microsoft 365 Account

1. Right-click the **M365Agent** project in Solution Explorer
2. Select **Microsoft 365 Agents Toolkit** > **Select Microsoft 365 Account**
3. Sign in with your **Microsoft 365 work or school account**

### Step 6: Start Debugging

1. Set the **Startup Item** to **Microsoft Teams (browser)**
2. Press **F5** or select **Debug** > **Start Debugging** to launch the application
3. Follow the instructions for provisioning necessary infrastructure when prompted

### Step 7: Grant Admin Consent

1. After deployment completes, navigate to the [Microsoft Entra ID portal](https://portal.azure.com/#view/Microsoft_AAD_IAM/ActiveDirectoryMenuBlade/~/Overview)
2. Search for the application using the `AAD_APP_CLIENT_ID` value from `M365Agent/env/.env.local`
3. Navigate to the **API permissions** tab
4. Click **Grant admin consent**

## Deploying to Azure

Here are the instructions to run the sample in **Visual Studio 2026**.

1. Clone the repo to your local workspace or directly download the source code
2. Download [Visual Studio 2026](https://visualstudio.microsoft.com/) and install [Microsoft 365 Agents Toolkit for Visual Studio](https://aka.ms/teams-toolkit-vs).
3. Open the project in Visual Studio
4. Open **env/.env.dev.user** file, set value for `SECRET_AZURE_OPENAI_API_KEY`, `AZURE_OPENAI_ENDPOINT` and `AZURE_OPENAI_DEPLOYMENT_NAME`
5. Open **m365agents.yml** file, go to `Project` menu and select `Microsoft 365 Agents Toolkit` -> `Provision in the Cloud`
6. Once provision is completed, open `Project` menu and select `Microsoft 365 Agents Toolkit` -> `Deploy to the Cloud`
7. Grant admin consent for application with `AAD_APP_CLIENT_ID` in `M365Agent/env/.env.dev` same as step 7 in local debug.

## Testing the Agent in Teams

### Step 1: Install and Test the Agent

1. After the previous debugging step completes, a Teams web browser window will pop up automatically
2. In the Teams web browser window, select **Add** to install the application
3. In the chat interface, type any message to interact with your travel agent
4. Try asking questions about travel policies, flight bookings, or hotel recommendations

> **Note**: For local debugging using the Microsoft 365 Agents Toolkit CLI, refer to the [CLI debugging setup guide](https://aka.ms/teamsfx-cli-debugging).

## Customizing the Travel Agent

You can extend the Travel Agent's capabilities by:

1. **Adding Custom Plugins**: Create additional plugins in the `TravelAgent/Bot/Plugins/` directory to handle specific travel scenarios
2. **Modifying Company Policies**: Update the sample documents in `TravelAgent/SampleDocuments/` with your organization's actual travel policies
3. **Integrating External APIs**: Replace the mocked methods in `TravelAgent/Bot/Plugins/DataPlugin.cs` with actual connections to airline, hotel, or car rental APIs for real-time booking capabilities
4. **Enhancing Conversation Flow**: Modify the conversation logic to handle more complex travel planning scenarios

## Configuration Options

- **Azure OpenAI Models**: The sample supports different Azure OpenAI deployment models. Configure in the environment settings.
- **Retrieval Sources**: Customize the data sources by modifying the Retrieval Plugin configuration to point to specific SharePoint sites or document libraries.
- **Authentication Scopes**: Adjust the required permissions in the application manifest based on your specific use case.

## Troubleshooting

### Common Issues and Solutions

#### 1. Azure OpenAI Connection Errors

**Problem**: `Error: Unable to connect to Azure OpenAI`

**Solutions**:
- Verify your Azure OpenAI API key in `env/.env.local.user`
- Ensure the endpoint URL is correct (should include https://)
- Check that your Azure OpenAI deployment name matches the model deployed
- Verify your Azure subscription has access to Azure OpenAI

#### 2. Retrieval API Not Finding Documents

**Problem**: Agent responds with "I couldn't find any relevant policies"

**Solutions**:
- Verify documents are uploaded to OneDrive for Business or SharePoint
- For OneDrive: Documents are available immediately
- For SharePoint: Wait 2-4 hours for indexing to complete
- Check the `filterExpression` in `RetrievalPlugin.cs` matches your document location
- Ensure the path format is correct:
  - OneDrive: `path:"https://{tenant}-my.sharepoint.com/personal/{user}/Documents/{folder}"`
  - SharePoint: `path:"https://{tenant}.sharepoint.com/sites/{site}"`
- Verify admin consent has been granted for Microsoft Graph permissions

#### 3. MCP Flight Tools Not Loading

**Problem**: Agent can't search for flights or says flight search is unavailable

**Solutions**:
- Check that Flights.Api is running (should be on http://localhost:5000 by default)
- Verify the connection string in TravelAgent's configuration points to Flights.Api
- Check the console output for MCP connection messages
- Ensure both TravelAgent and Flights.Api are running simultaneously
- If using .NET Aspire AppHost, verify both services are started

#### 4. Authentication Failures

**Problem**: `Error: User authentication failed` or sign-in loop

**Solutions**:
- Grant admin consent in Microsoft Entra ID portal
- Verify the AAD_APP_CLIENT_ID is correct in `M365Agent/env/.env.local`
- Check that the bot is registered in Azure with correct redirect URIs
- Ensure your Microsoft 365 account has appropriate permissions
- Try signing out and back in to Teams

#### 5. Teams Installation Fails

**Problem**: Can't install or sideload the app in Teams

**Solutions**:
- Verify your Microsoft 365 tenant allows sideloading
- Check that the app manifest is valid (no JSON errors)
- Ensure the dev tunnel is running and accessible
- Verify the messaging endpoint in the manifest matches the dev tunnel URL
- Try creating a new dev tunnel if the current one is expired

#### 6. Bot Doesn't Respond in Teams

**Problem**: Messages sent but no response from bot

**Solutions**:
- Check that the TravelAgent application is running
- Look for errors in the Visual Studio debug output
- Verify the dev tunnel is active and pointing to the correct port
- Check network connectivity
- Review Application Insights logs (if configured)

#### 7. Build Errors

**Problem**: Solution won't build or has compilation errors

**Solutions**:
- Ensure .NET 9.0 SDK is installed
- Run `dotnet restore` to restore NuGet packages
- Clean and rebuild the solution
- Update Visual Studio to the latest version
- Check for package version conflicts in .csproj files

### Getting More Help

If you continue to experience issues:

1. **Check the logs**: Review console output and error messages carefully
2. **Review documentation**: See [ARCHITECTURE.md](./ARCHITECTURE.md) for system details
3. **Search issues**: Check [existing issues](https://github.com/qmatteoq/travel-agent/issues) for similar problems
4. **Create an issue**: Report your problem with:
   - Error messages and logs
   - Steps to reproduce
   - Your environment (OS, .NET version, Visual Studio version)
   - Screenshots if applicable
