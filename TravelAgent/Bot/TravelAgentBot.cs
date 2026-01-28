using Microsoft.Agents.Builder;
using Microsoft.Agents.Builder.App;
using Microsoft.Agents.Builder.State;
using Microsoft.Agents.Core.Models;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.AI;


namespace TravelAgent.Bot;

/// <summary>
/// The main bot application that handles conversation flow and message processing.
/// This bot integrates the TravelAgent with the Microsoft Teams interface,
/// manages authentication, and coordinates streaming responses.
/// </summary>
public class TravelAgentBot : AgentApplication
{
    private Agents.TravelAgent _travelAgent;
    private IChatClient _chatClient;
    private readonly IConfiguration _configuration;
    private readonly ILoggerFactory _loggerFactory;

    /// <summary>
    /// Initializes a new instance of the TravelAgentBot.
    /// Sets up event handlers for conversation updates and message activities.
    /// </summary>
    /// <param name="options">Agent application configuration options</param>
    /// <param name="chatClient">The chat client for AI interactions (Azure OpenAI)</param>
    /// <param name="configuration">Application configuration</param>
    /// <param name="loggerFactory">Logger factory for diagnostics</param>
    public TravelAgentBot(AgentApplicationOptions options, IChatClient chatClient, IConfiguration configuration, ILoggerFactory loggerFactory) : base(options)
    {
        _chatClient = chatClient ?? throw new ArgumentNullException(nameof(chatClient));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _loggerFactory = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));

        // Register handler for when new members join the conversation
        OnConversationUpdate(ConversationUpdateEvents.MembersAdded, WelcomeMessageAsync);
        
        // Register handler for message activities with auto sign-in for Microsoft Graph
        OnActivity(ActivityTypes.Message, MessageActivityAsync, rank: RouteRank.Last, autoSignInHandlers: ["graph"]);
    }

    /// <summary>
    /// Handles incoming message activities from users.
    /// This method orchestrates the entire conversation flow:
    /// 1. Sets up the service collection for dependency injection
    /// 2. Initializes streaming response to provide real-time feedback
    /// 3. Retrieves or creates chat history for context
    /// 4. Creates the TravelAgent with all necessary tools
    /// 5. Invokes the agent to process the user's message
    /// 6. Streams the response back to the user
    /// </summary>
    /// <param name="turnContext">Context for the current turn of conversation</param>
    /// <param name="turnState">State management for the current turn</param>
    /// <param name="cancellationToken">Cancellation token for async operations</param>
    protected async Task MessageActivityAsync(ITurnContext turnContext, ITurnState turnState, CancellationToken cancellationToken)
    {
        // Setup local service collection for dependency injection
        // This makes turn-specific services available to plugins and tools
        ServiceCollection serviceCollection = [
            new ServiceDescriptor(typeof(ITurnState), turnState),
            new ServiceDescriptor(typeof(ITurnContext), turnContext),
            new ServiceDescriptor(typeof(IChatClient), _chatClient),
        ];

        // Start streaming response to provide immediate feedback to the user
        await turnContext.StreamingResponse.QueueInformativeUpdateAsync("Working on a response for you");

        // Retrieve chat history to maintain conversation context
        // This allows the agent to reference previous messages
        IList<ChatMessage> chatHistory = turnState.GetValue("conversation.chatHistory", () => new List<ChatMessage>());
        
        // Create a new TravelAgent instance with all tools configured
        _travelAgent = await Agents.TravelAgent.CreateAsync(_chatClient, this, turnContext, _configuration, _loggerFactory);

        // Invoke the TravelAgent to process the user's message
        var travelResponse = await _travelAgent.InvokeAgentAsync(turnContext.Activity.Text, chatHistory);
        if (travelResponse == null)
        {
            turnContext.StreamingResponse.QueueTextChunk("Sorry, I couldn't get the travel information at the moment.");
            await turnContext.StreamingResponse.EndStreamAsync(cancellationToken);
            return;
        }

        // Queue the agent's response for streaming to the user
        turnContext.StreamingResponse.QueueTextChunk(travelResponse);

        // Complete the streaming response
        await turnContext.StreamingResponse.EndStreamAsync(cancellationToken);
    }

    /// <summary>
    /// Sends a welcome message when new members join the conversation.
    /// This provides users with an initial greeting and explains the bot's purpose.
    /// </summary>
    /// <param name="turnContext">Context for the current turn of conversation</param>
    /// <param name="turnState">State management for the current turn</param>
    /// <param name="cancellationToken">Cancellation token for async operations</param>
    protected async Task WelcomeMessageAsync(ITurnContext turnContext, ITurnState turnState, CancellationToken cancellationToken)
    {
        foreach (ChannelAccount member in turnContext.Activity.MembersAdded)
        {
            // Don't send a welcome message to the bot itself
            if (member.Id != turnContext.Activity.Recipient.Id)
            {
                await turnContext.SendActivityAsync(MessageFactory.Text("Hello and Welcome! I'm here to help with all your travel information needs!"), cancellationToken);
            }
        }
    }
}