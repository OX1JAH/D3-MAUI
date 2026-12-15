// Port of d3-fetch/src/image.js
namespace D3Net;

/// <summary>
/// A loaded image (JS the <c>HTMLImageElement</c> that <c>d3.image</c> resolves to). The core library has no image
/// decoder: this carries the source, the fetched bytes and their MIME type, and the properties given as
/// <c>init</c> (JS <c>image[key] = init[key]</c>, e.g. <c>crossOrigin</c>, <c>width</c>). The MAUI layer turns it
/// into an <c>ImageSource</c> / <c>IImage</c> (e.g. <c>ImageSource.FromStream(() =&gt; new MemoryStream(image.Bytes))</c>).
/// </summary>
public sealed class FetchImage
{
    internal FetchImage(string src, byte[] bytes, string type, IReadOnlyDictionary<string, object?> properties)
    {
        Src = src;
        Bytes = bytes;
        Type = type;
        Properties = properties;
    }

    /// <summary>The input the image was loaded from (JS <c>image.src</c>, as given).</summary>
    public string Src { get; }

    /// <summary>The encoded image data (PNG, JPEG, SVG…).</summary>
    public byte[] Bytes { get; }

    /// <summary>The MIME type of the data (as <see cref="FetchBlob.Type"/>), or <c>""</c>.</summary>
    public string Type { get; }

    /// <summary>The properties assigned from <c>init</c>, in order.</summary>
    public IReadOnlyDictionary<string, object?> Properties { get; }

    /// <summary>A property assigned from <c>init</c> (JS <c>image[key]</c>), or null.</summary>
    public object? this[string key] => Properties.TryGetValue(key, out var v) ? v : null;
}

public static partial class D3
{
    // export default function(input, init) {
    //   return new Promise(function(resolve, reject) {
    //     var image = new Image;
    //     for (var key in init) image[key] = init[key];
    //     image.onerror = reject;
    //     image.onload = function() { resolve(image); };
    //     image.src = input;
    //   });
    // }
    /// <summary>
    /// Loads the image at <paramref name="input"/> (JS <c>d3.image(input[, init])</c>). <paramref name="init"/> holds
    /// properties to set on the image (JS <c>{crossOrigin: "anonymous"}</c>); they are recorded on the result and are not
    /// request options. The image is fetched through <see cref="FetchContext"/> like the other d3-fetch functions; a
    /// failed load (a status that is not 2xx; JS rejects with the image's error event) throws
    /// <see cref="HttpRequestException"/> with the message <c>"{status} {statusText}"</c>. The data is not decoded.
    /// </summary>
    public static async Task<FetchImage> Image(string input, IEnumerable<KeyValuePair<string, object?>>? init = null)
    {
        var properties = new Dictionary<string, object?>(StringComparer.Ordinal);
        if (init != null) foreach (var (key, value) in init) properties[key] = value;
        var response = await FetchCore.Fetch(input, null).ConfigureAwait(false);
        if (!response.Ok) throw response.Error();
        return new FetchImage(input, response.Body, FetchCore.BlobType(response.ContentType), properties);
    }
}
