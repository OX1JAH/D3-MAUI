// Port of d3-fetch/src/text.js
namespace D3Net;

public static partial class D3
{
    // export default function(input, init) {
    //   return fetch(input, init).then(responseText);
    // }
    /// <summary>
    /// Fetches the text file at <paramref name="input"/> (JS <c>d3.text(input[, init])</c>). The body is decoded as
    /// UTF-8 whatever the charset, and a leading byte order mark is removed, as fetch's <c>response.text()</c> does.
    /// A response whose status is not 2xx throws <see cref="HttpRequestException"/> with the message
    /// <c>"{status} {statusText}"</c>.
    /// </summary>
    public static async Task<string> Text(string input, FetchInit? init = null) =>
        FetchTextResponse.ResponseText(await FetchCore.Fetch(input, init).ConfigureAwait(false));
}

internal static class FetchTextResponse
{
    // function responseText(response) {
    //   if (!response.ok) throw new Error(response.status + " " + response.statusText);
    //   return response.text();
    // }
    public static string ResponseText(FetchResponse response)
    {
        if (!response.Ok) throw response.Error();
        return response.Text();
    }
}
