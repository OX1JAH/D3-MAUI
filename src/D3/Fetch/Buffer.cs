// Port of d3-fetch/src/buffer.js
namespace D3Net;

public static partial class D3
{
    // export default function(input, init) {
    //   return fetch(input, init).then(responseArrayBuffer);
    // }
    /// <summary>
    /// Fetches the binary file at <paramref name="input"/> as bytes (JS <c>d3.buffer(input[, init])</c>, an
    /// ArrayBuffer). A response whose status is not 2xx throws <see cref="HttpRequestException"/> with the message
    /// <c>"{status} {statusText}"</c>.
    /// </summary>
    public static async Task<byte[]> Buffer(string input, FetchInit? init = null) =>
        FetchBufferResponse.ResponseArrayBuffer(await FetchCore.Fetch(input, init).ConfigureAwait(false));
}

internal static class FetchBufferResponse
{
    // function responseArrayBuffer(response) {
    //   if (!response.ok) throw new Error(response.status + " " + response.statusText);
    //   return response.arrayBuffer();
    // }
    public static byte[] ResponseArrayBuffer(FetchResponse response)
    {
        if (!response.Ok) throw response.Error();
        return response.Body;
    }
}
