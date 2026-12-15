// Port of d3-fetch/src/json.js
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;

namespace D3Net;

public static partial class D3
{
    // export default function(input, init) {
    //   return fetch(input, init).then(responseJson);
    // }
    /// <summary>
    /// Fetches the JSON file at <paramref name="input"/> and parses it (JS <c>d3.json(input[, init])</c>):
    /// objects are <see cref="JsonObject"/>, arrays <see cref="JsonArray"/>, other values <see cref="JsonValue"/>;
    /// JSON <c>null</c>, and a 204/205 response (JS <c>undefined</c>), give null. Invalid JSON throws
    /// <see cref="JsonException"/>; a status that is not 2xx throws <see cref="HttpRequestException"/> with the message
    /// <c>"{status} {statusText}"</c>.
    /// </summary>
    public static async Task<JsonNode?> Json(string input, FetchInit? init = null)
    {
        var response = await FetchCore.Fetch(input, init).ConfigureAwait(false);
        return FetchJson.ResponseJson(response, out var text) ? JsonNode.Parse(text, documentOptions: FetchJson.DocumentOptions) : null;
    }

    /// <summary>
    /// Fetches the JSON file at <paramref name="input"/> and deserializes it to <typeparamref name="T"/> with
    /// System.Text.Json (typed form of <c>d3.json</c>); 204/205 give <c>default</c>. Uses reflection: prefer the
    /// <see cref="JsonTypeInfo{T}"/> overload in trimmed or AOT-compiled apps.
    /// </summary>
    [RequiresUnreferencedCode("JSON deserialization of arbitrary types may need types removed by trimming; use the JsonTypeInfo<T> overload.")]
    [RequiresDynamicCode("JSON deserialization of arbitrary types may need runtime code generation; use the JsonTypeInfo<T> overload.")]
    public static async Task<T?> Json<T>(string input, FetchInit? init = null, JsonSerializerOptions? options = null)
    {
        var response = await FetchCore.Fetch(input, init).ConfigureAwait(false);
        return FetchJson.ResponseJson(response, out var text) ? JsonSerializer.Deserialize<T>(text, options) : default;
    }

    /// <summary>Typed <c>d3.json</c> with source-generated metadata (trimming- and AOT-safe).</summary>
    public static async Task<T?> Json<T>(string input, JsonTypeInfo<T> typeInfo, FetchInit? init = null)
    {
        var response = await FetchCore.Fetch(input, init).ConfigureAwait(false);
        return FetchJson.ResponseJson(response, out var text) ? JsonSerializer.Deserialize(text, typeInfo) : default;
    }
}

internal static class FetchJson
{
    // function responseJson(response) {
    //   if (!response.ok) throw new Error(response.status + " " + response.statusText);
    //   if (response.status === 204 || response.status === 205) return;
    //   return response.json();
    // }
    // Returns false for 204/205 (JS undefined); otherwise the UTF-8 text to parse.
    public static bool ResponseJson(FetchResponse response, out string text)
    {
        if (!response.Ok) throw response.Error();
        text = "";
        if (response.Status == 204 || response.Status == 205) return false;
        text = response.Text();
        return true;
    }

    // JSON.parse has no nesting limit; System.Text.Json's default is 64.
    public static readonly JsonDocumentOptions DocumentOptions = new() { MaxDepth = 4096 };
}
