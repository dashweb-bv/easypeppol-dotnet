using System.Text.Json;
using System.Text.Json.Serialization;

namespace EasyPeppol;

/// <summary>What every type of the API has.</summary>
public abstract class ApiObject
{
    private protected ApiObject()
    {
    }

    /// <summary>
    /// The fields that this version of the package does not know, by their name in
    /// the JSON. They are sent too, so an invoice that you send back stays whole.
    /// </summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>The JSON of it, such as to show an answer.</summary>
    public override string ToString() => JsonSerializer.Serialize(this, Http.Json.GetTypeInfo(GetType()));
}
