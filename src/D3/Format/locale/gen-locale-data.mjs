// Generates FormatLocaleDefinitions.cs from the d3-format locale JSON files in this folder
// (copied verbatim from upstream/d3-format/locale/). Run from the repository root:
//   node src/D3/Format/locale/gen-locale-data.mjs
import {readdirSync, readFileSync, writeFileSync} from "node:fs";
import {dirname, join} from "node:path";
import {fileURLToPath} from "node:url";

const dir = dirname(fileURLToPath(import.meta.url));
const files = readdirSync(dir).filter(f => /\.json$/i.test(f)).sort();

// C# string literal with every non-ASCII or control character escaped as \uXXXX.
function str(s) {
  let out = "\"";
  for (const ch of String(s)) {
    for (let i = 0; i < ch.length; ++i) {
      const c = ch.charCodeAt(i);
      if (c === 0x22) out += "\\\"";
      else if (c === 0x5c) out += "\\\\";
      else if (c < 0x20 || c > 0x7e) out += "\\u" + c.toString(16).padStart(4, "0");
      else out += ch[i];
    }
  }
  return out + "\"";
}

const entries = files.map(file => {
  const name = file.replace(/\.json$/i, "");
  const def = JSON.parse(readFileSync(join(dir, file), "utf8"));
  const props = [];
  for (const [key, value] of Object.entries(def)) {
    const prop = key[0].toUpperCase() + key.slice(1);
    switch (key) {
      case "decimal": case "thousands": case "percent": case "minus": case "nan":
        props.push(`${prop} = ${str(value)}`); break;
      case "grouping":
        props.push(`${prop} = new double[] { ${value.map(Number).join(", ")} }`); break;
      case "currency": case "numerals":
        props.push(`${prop} = new string[] { ${value.map(str).join(", ")} }`); break;
      default: throw new Error(`unknown key ${key} in ${file}`);
    }
  }
  return `        [${str(name)}] = () => new FormatLocaleDefinition { ${props.join(", ")} },`;
});

writeFileSync(join(dir, "FormatLocaleDefinitions.cs"), `// Generated from d3-format/locale/*.json by gen-locale-data.mjs (same folder) — do not edit by hand.
namespace D3Net;

/// <summary>
/// The locale definitions shipped with d3-format (the JSON files in <c>d3-format/locale/</c>, e.g. "fr-FR"), built
/// into the library. Use <c>D3.FormatLocale(FormatLocaleDefinitions.Get("fr-FR"))</c>. The JSON originals are in
/// <c>src/D3/Format/locale/</c> and can also be loaded with <see cref="FormatLocaleDefinition.FromJson(string)"/>.
/// </summary>
public static class FormatLocaleDefinitions
{
    private static readonly Dictionary<string, Func<FormatLocaleDefinition>> Table = new(StringComparer.Ordinal)
    {
${entries.join("\n")}
    };

    /// <summary>The names of the built-in locales (e.g. "en-US"), in ordinal order.</summary>
    public static IReadOnlyList<string> Names { get; } = [.. Table.Keys];

    /// <summary>Returns a new copy of the named locale definition; throws <see cref="KeyNotFoundException"/> if unknown.</summary>
    public static FormatLocaleDefinition Get(string name) =>
        Table.TryGetValue(name, out var f) ? f() : throw new KeyNotFoundException("unknown format locale: " + name);

    /// <summary>Returns a new copy of the named locale definition, or null if there is no such locale.</summary>
    public static FormatLocaleDefinition? TryGet(string name) => Table.TryGetValue(name, out var f) ? f() : null;
}
`);
console.log(`wrote ${files.length} locales`);
