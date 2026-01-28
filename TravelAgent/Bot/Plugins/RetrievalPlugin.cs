using System.ComponentModel;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Agents.Builder.App;
using Microsoft.Agents.Builder;

namespace TravelAgent.Bot.Plugins
{
    /// <summary>
    /// Plugin for retrieving company travel policy documents using Microsoft 365 Copilot Retrieval API.
    /// This plugin enables the agent to search and access documents stored in SharePoint or OneDrive,
    /// providing contextual information about travel policies, expenses, and guidelines.
    /// </summary>
    public class RetrievalPlugin
    {
        private static readonly HttpClient _httpClient = new();
        private readonly AgentApplication _app;
        private readonly ITurnContext _turnContext;

        /// <summary>
        /// Initializes a new instance of the RetrievalPlugin.
        /// </summary>
        /// <param name="app">The agent application for accessing user authorization</param>
        /// <param name="turnContext">The turn context for the current conversation</param>
        public RetrievalPlugin(AgentApplication app, ITurnContext turnContext)
        {
            _app = app ?? throw new ArgumentNullException(nameof(app));
            _turnContext = turnContext ?? throw new ArgumentNullException(nameof(turnContext));
        }

        /// <summary>
        /// Retrieves travel policy information from Microsoft 365 using the Copilot Retrieval API.
        /// This method searches company documents stored in SharePoint or OneDrive for Business
        /// and returns relevant excerpts with links to the source documents.
        /// 
        /// Configuration notes:
        /// - dataSource: Can be "sharePoint" or "oneDriveBusiness"
        /// - filterExpression: Specifies the location of documents to search
        ///   - For OneDrive: path:"https://{tenant}-my.sharepoint.com/personal/{user}/Documents/{folder}"
        ///   - For SharePoint: path:"https://{tenant}.sharepoint.com/sites/{site}"
        /// - maximumNumberOfResults: Limits the number of document excerpts returned
        /// </summary>
        /// <param name="userquery">The user's query to search for in the documents</param>
        /// <returns>JSON response containing relevant document excerpts and metadata</returns>
        [Description("This function talks to Microsoft 365 Copilot Retrieval API and gets travel policies about expenses and reimbursements, flight booking, ground transportation, hotel accommodations which are nicely formatted. " +
            "It accepts user query as input and send out a chunk of relevant text and a link to the file in the results.")]
        public async Task<string> BuildRetrievalAsync([Description("The query of the user.")]string userquery)
        {
            // Get access token for Microsoft Graph API with user's credentials
            string accessToken = await _app.UserAuthorization.GetTurnTokenAsync(_turnContext, "graph");

            try
            {
                // Build the request body for the Retrieval API
                // IMPORTANT: Update dataSource and filterExpression to match your document location
                var requestBody = new
                {
                    queryString = userquery,
                    dataSource = "sharePoint",  // Or "oneDriveBusiness" for OneDrive
                    filterExpression = "path:\"https://m365cpi95634428.sharepoint.com/sites/TravelPolicies\"",  // Update with your SharePoint/OneDrive path
                    resourceMetadata = new[] { "title" },  // Request document titles in the response
                    maximumNumberOfResults = 10
                };

                var jsonContent = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // Create and send the request to Microsoft Graph Retrieval API
                var request = new HttpRequestMessage(HttpMethod.Post, "https://graph.microsoft.com/beta/copilot/retrieval");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                request.Content = content;

                var response = await _httpClient.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return $"Error: {response.StatusCode} - {responseContent}";
                }

                return responseContent;
            }
            catch (Exception ex)
            {
                return $"Exception: {ex.GetType().Name} - {ex.Message}\nStackTrace: {ex.StackTrace}";
            }
        }
    }
}