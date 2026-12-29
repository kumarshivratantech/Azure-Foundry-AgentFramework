using System.Text.Json.Serialization;

namespace WebAppAIAgent.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum IntentParserEnum
{
    Order,
    Shipping,
    Inventory,
    Customer,
    Other
}
