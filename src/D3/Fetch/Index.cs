// Port of d3-fetch/src/index.js
//
// export {default as blob} from "./blob.js";          → D3.Blob(input[, init])            → Task<FetchBlob>
// export {default as buffer} from "./buffer.js";      → D3.Buffer(input[, init])          → Task<byte[]>
// export {default as dsv, csv, tsv} from "./dsv.js";  → D3.Dsv(delimiter, input[, init][, row]), D3.Csv, D3.Tsv
// export {default as image} from "./image.js";        → D3.Image(input[, init])           → Task<FetchImage>
// export {default as json} from "./json.js";          → D3.Json(input[, init])            → Task<JsonNode?> (+ Json<T>)
// export {default as text} from "./text.js";          → D3.Text(input[, init])            → Task<string>
// export {default as xml, html, svg} from "./xml.js"; → D3.Xml, D3.Html, D3.Svg           → Task<DomDocument>
//
// fetch itself, RequestInit and the transport: FetchCore.cs (FetchInit, FetchContext).
namespace D3Net;
