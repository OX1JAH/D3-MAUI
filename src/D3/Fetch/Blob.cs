// Port of d3-fetch/src/blob.js
namespace D3Net;

/// <summary>
/// The body of a response as binary data with its MIME type (JS <c>Blob</c>, the result of <c>d3.blob</c>).
/// </summary>
public sealed class FetchBlob
{
    private readonly byte[] _bytes;

    /// <summary>A blob over <paramref name="bytes"/> (not copied) with MIME type <paramref name="type"/>.</summary>
    public FetchBlob(byte[] bytes, string type = "")
    {
        _bytes = bytes ?? throw new ArgumentNullException(nameof(bytes));
        Type = type ?? "";
    }

    /// <summary>The bytes (JS <c>blob.arrayBuffer()</c>).</summary>
    public byte[] Bytes => _bytes;

    /// <summary>The size in bytes (JS <c>blob.size</c>).</summary>
    public long Size => _bytes.LongLength;

    /// <summary>
    /// The MIME type (JS <c>blob.type</c>): the response's Content-Type serialized as fetch does
    /// (<c>"text/plain;charset=utf-8"</c>), or <c>""</c>.
    /// </summary>
    public string Type { get; }

    /// <summary>The bytes decoded as UTF-8 (JS <c>blob.text()</c>).</summary>
    public string Text() => FetchCore.Utf8Decode(_bytes);
}

public static partial class D3
{
    // export default function(input, init) {
    //   return fetch(input, init).then(responseBlob);
    // }
    /// <summary>
    /// Fetches the binary file at <paramref name="input"/> as a <see cref="FetchBlob"/> (JS <c>d3.blob(input[, init])</c>).
    /// A response whose status is not 2xx throws <see cref="HttpRequestException"/> with the message
    /// <c>"{status} {statusText}"</c>. See <see cref="FetchContext"/> for how inputs are resolved.
    /// </summary>
    public static async Task<FetchBlob> Blob(string input, FetchInit? init = null) =>
        FetchBlobResponse.ResponseBlob(await FetchCore.Fetch(input, init).ConfigureAwait(false));
}

internal static class FetchBlobResponse
{
    // function responseBlob(response) {
    //   if (!response.ok) throw new Error(response.status + " " + response.statusText);
    //   return response.blob();
    // }
    public static FetchBlob ResponseBlob(FetchResponse response)
    {
        if (!response.Ok) throw response.Error();
        return new FetchBlob(response.Body, FetchCore.BlobType(response.ContentType));
    }
}
