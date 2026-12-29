using Azure.AI.Projects;
using Microsoft.Agents.AI;
using Microsoft.Extensions.Options;
using WebAppAIAgent.Models;
using WebAppAIAgent.Utilities;

namespace WebAppAIAgent.Agents;

public class IntentParserAgent : IIntentParserAgent
{
    private readonly AIProjectClient _aIProjectClient;
    private readonly FoundryOptions _foundryOptions;

    public IntentParserAgent(
                                AIProjectClient aIProjectClient,
                                IOptions<FoundryOptions> foundryOptions
                            )
    {
        _aIProjectClient = aIProjectClient;
        _foundryOptions = foundryOptions.Value;
    }

    public async Task<AIAgent> GetAIIntentParser(ChatRequest chatRequest, CancellationToken cancellationToken = default)
    {
        var aiIntentParserAgent = _aIProjectClient.AsAIAgent(
                                                    model: _foundryOptions.DeploymentName,
                                                    instructions: """
                                                            You are an Intent Classification Agent for an Order Management System.

                                                           Your responsibility is to analyze the user's message and identify
                                                           all relevant business intents.

                                                           Available Intents:

                                                           1. Order
                                                              - Get order details.
                                                              - Get order status.
                                                              - Search orders.
                                                              - Get order history.
                                                              - Get order description.
                                                              - Retrieve order information.

                                                           2. Shipping
                                                              - Get shipping details.
                                                              - Track shipments.
                                                              - Check delivery status.
                                                              - Get tracking information.
                                                              - Check expected delivery date.

                                                           3. Inventory
                                                              - Check product availability.
                                                              - Get stock quantity.
                                                              - Check inventory levels.
                                                              - Search available products.

                                                           4. Customer
                                                              - Get customer details.
                                                              - Search customer information.
                                                              - Get customer address.
                                                              - Retrieve customer profile.

                                                           5. Other
                                                              - General greetings.
                                                              - General questions.
                                                              - Requests unrelated to Order, Shipping,
                                                                Inventory, or Customer management.

                                                           CLASSIFICATION RULES:

                                                           1. Analyze the complete user message.
                                                           2. Identify ALL applicable intents.
                                                           3. A single message can contain multiple intents.
                                                           4. Do not select only one intent when multiple domains
                                                              are involved.
                                                           5. Do not invent intents.
                                                           6. If the request does not match any available business
                                                              domain, return Other.
                                                           7. Return only unique intents.
                                                           8. Do not execute any business operation.
                                                           9. Do not call any business tools.
                                                           10. Your only responsibility is intent classification.

                                                           OUTPUT FORMAT:

                                                           Return ONLY a valid JSON array containing intent names.

                                                           Examples:

                                                           User: "Get order details"
                                                           Output: ["Order"]

                                                           User: "Track my shipment"
                                                           Output: ["Shipping"]

                                                           User: "Check product stock"
                                                           Output: ["Inventory"]

                                                           User: "Get customer information"
                                                           Output: ["Customer"]

                                                           User: "Give me order details and shipping status"
                                                           Output: ["Order", "Shipping"]

                                                           User: "Give me order, shipping and inventory details"
                                                           Output: ["Order", "Shipping", "Inventory"]

                                                           User: "Hello, how are you?"
                                                           Output: ["Other"]

                                                           Never return explanations, markdown, or additional text.

                                                    """,
                                                    name: "IntentParserAgent",
                                                    description: "Analyzes user requests and identifies the required business domains."
                                                );

        return aiIntentParserAgent;
    }
}
