// ApiDump: writes the public API of D3.dll and D3.Maui.dll to JSON for the website's API reference.
//
// Source of truth: the compiled assemblies and their XML doc files, read through Roslyn metadata symbols (so
// signatures come out as C#, with nullability, tuple names, defaults, params/ref/out/in). A second, source-only
// Roslyn compilation of src/ supplies the file and line of each symbol and an independent count of public
// declarations. Usage (see tools/site/api_gen.py --refresh):
//
//   ApiDump --root <repo> --bin <folder with D3.dll, D3.Maui.dll and their .xml> --assets <D3.Maui project.assets.json>
//           --usings <D3 GlobalUsings.g.cs> --maui-usings <D3.Maui GlobalUsings.g.cs> --out <api.json>

using System.Collections.Immutable;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var opts = ParseArgs(args);
string root = Path.GetFullPath(opts["--root"]);
string bin = Path.GetFullPath(opts["--bin"]);
string outPath = Path.GetFullPath(opts["--out"]);

// ---------- references ----------
var refPaths = new List<string>();
string runtimeDir = Path.GetDirectoryName(typeof(object).Assembly.Location)!;            // .../shared/Microsoft.NETCore.App/10.x
string dotnetRoot = Path.GetFullPath(Path.Combine(runtimeDir, "..", "..", ".."));
string refPackRoot = Path.Combine(dotnetRoot, "packs", "Microsoft.NETCore.App.Ref");
string refPack = Directory.GetDirectories(refPackRoot).Where(d => Path.GetFileName(d).StartsWith("10.", StringComparison.Ordinal))
    .OrderBy(d => Version.Parse(Path.GetFileName(d).Split('-')[0])).Last();
string refDir = Path.Combine(refPack, "ref", "net10.0");
refPaths.AddRange(Directory.GetFiles(refDir, "*.dll"));

// NuGet compile assets of D3.Maui (MAUI, Microsoft.Extensions.*).
using (var assets = JsonDocument.Parse(File.ReadAllText(opts["--assets"])))
{
    var pkgFolders = assets.RootElement.GetProperty("packageFolders").EnumerateObject().Select(p => p.Name).ToList();
    var libs = assets.RootElement.GetProperty("libraries");
    var target = assets.RootElement.GetProperty("targets").EnumerateObject().First(t => t.Name == "net10.0").Value;
    foreach (var lib in target.EnumerateObject())
    {
        if (!lib.Value.TryGetProperty("type", out var type) || type.GetString() != "package") continue;
        if (!lib.Value.TryGetProperty("compile", out var compile)) continue;
        string libPath = libs.GetProperty(lib.Name).GetProperty("path").GetString()!;
        foreach (var c in compile.EnumerateObject())
        {
            if (!c.Name.EndsWith(".dll", StringComparison.Ordinal)) continue;
            foreach (var f in pkgFolders)
            {
                var p = Path.Combine(f, libPath, c.Name);
                if (File.Exists(p)) { refPaths.Add(p); break; }
            }
        }
    }
}

MetadataReference MakeRef(string dll)
{
    var xml = Path.ChangeExtension(dll, ".xml");
    return File.Exists(xml)
        ? MetadataReference.CreateFromFile(dll, documentation: new XmlDocs(xml))
        : MetadataReference.CreateFromFile(dll);
}

var frameworkRefs = refPaths.Select(MakeRef).ToList();
var d3Ref = MakeRef(Path.Combine(bin, "D3.dll"));
var mauiRef = MakeRef(Path.Combine(bin, "D3.Maui.dll"));
var metaComp = CSharpCompilation.Create("ApiDumpMeta", references: frameworkRefs.Append(d3Ref).Append(mauiRef),
    options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
var d3Asm = (IAssemblySymbol)metaComp.GetAssemblyOrModuleSymbol(d3Ref)!;
var mauiAsm = (IAssemblySymbol)metaComp.GetAssemblyOrModuleSymbol(mauiRef)!;
var ourAssemblies = new HashSet<IAssemblySymbol>(SymbolEqualityComparer.Default) { d3Asm, mauiAsm };

// ---------- source compilations (locations + independent count) ----------
var parseOpts = new CSharpParseOptions(LanguageVersion.CSharp14, DocumentationMode.Parse,
    preprocessorSymbols: ["NET", "NET10_0", "NETCOREAPP", "NET5_0_OR_GREATER", "NET6_0_OR_GREATER", "NET7_0_OR_GREATER",
        "NET8_0_OR_GREATER", "NET9_0_OR_GREATER", "NET10_0_OR_GREATER", "NETCOREAPP3_1_OR_GREATER", "RELEASE"]);

List<SyntaxTree> ParseDir(string dir, string usingsFile)
{
    var files = Directory.GetFiles(dir, "*.cs", SearchOption.AllDirectories)
        .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                 && !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"))
        .OrderBy(f => f, StringComparer.Ordinal).ToList();
    var trees = files.Select(f => CSharpSyntaxTree.ParseText(File.ReadAllText(f), parseOpts, path: f)).ToList();
    trees.Add(CSharpSyntaxTree.ParseText(File.ReadAllText(usingsFile), parseOpts, path: "<globalusings>"));
    return trees;
}

var srcD3 = CSharpCompilation.Create("D3", ParseDir(Path.Combine(root, "src", "D3"), opts["--usings"]),
    frameworkRefs, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable, allowUnsafe: true));
var srcMaui = CSharpCompilation.Create("D3.Maui", ParseDir(Path.Combine(root, "src", "D3.Maui"), opts["--maui-usings"]),
    frameworkRefs.Append(srcD3.ToMetadataReference()), new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable, allowUnsafe: true));
foreach (var c in new[] { srcD3, srcMaui })
{
    var errs = c.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToList();
    Console.Error.WriteLine($"source compilation {c.AssemblyName}: {errs.Count} errors");
    foreach (var e in errs.Take(5)) Console.Error.WriteLine("  " + e);
}

// Line numbers as GitHub counts them (only \n ends a line; Roslyn also breaks on U+2028/U+2029/U+0085).
var newlineCache = new Dictionary<SyntaxTree, List<int>>();
int LineOf(Location l)
{
    var tree = l.SourceTree!;
    if (!newlineCache.TryGetValue(tree, out var nl))
    {
        var text = tree.GetText().ToString();
        nl = [];
        for (int i = 0; i < text.Length; i++) if (text[i] == '\n') nl.Add(i);
        newlineCache[tree] = nl;
    }
    int idx = nl.BinarySearch(l.SourceSpan.Start);
    return (idx >= 0 ? idx : ~idx) + 1;
}

string Rel(string p) => Path.GetRelativePath(root, p).Replace('\\', '/');

var srcLoc = new Dictionary<string, (string File, int Line)>(StringComparer.Ordinal);
var srcTypeLocs = new Dictionary<string, List<(string File, int Line)>>(StringComparer.Ordinal);
var srcImplicit = new HashSet<string>(StringComparer.Ordinal);
var srcPublicIds = new HashSet<string>(StringComparer.Ordinal);
void IndexSource(INamespaceOrTypeSymbol ns)
{
    foreach (var m in ns.GetMembers())
    {
        if (m is INamespaceSymbol n) { IndexSource(n); continue; }
        if (m is not INamedTypeSymbol t) continue;
        IndexType(t);
    }
}
void IndexType(INamedTypeSymbol t)
{
    var id = t.GetDocumentationCommentId();
    if (id is null) return;
    var locs = t.Locations.Where(l => l.IsInSource).Select(l => (Rel(l.SourceTree!.FilePath), LineOf(l))).ToList();
    srcTypeLocs[id] = locs;
    if (IsVisible(t)) srcPublicIds.Add(id);
    foreach (var m in t.GetMembers())
    {
        if (m is INamedTypeSymbol nt) { IndexType(nt); continue; }
        var mid = m.GetDocumentationCommentId();
        if (mid is null) continue;
        var l = m.Locations.FirstOrDefault(x => x.IsInSource);
        if (l is not null && !srcLoc.ContainsKey(mid)) srcLoc[mid] = (Rel(l.SourceTree!.FilePath), LineOf(l));
        if (m.IsImplicitlyDeclared) srcImplicit.Add(mid);
        if (Keep(m)) srcPublicIds.Add(mid);
    }
}
IndexSource(srcD3.Assembly.GlobalNamespace);
IndexSource(srcMaui.Assembly.GlobalNamespace);

// Syntax-only count of public declarations (independent of both semantic models). A partial type counts once and is
// public when any of its parts says so; record positional parameters count as properties.
static string TypeKey(BaseTypeDeclarationSyntax td)
{
    var names = new List<string>();
    for (SyntaxNode? n = td; n is not null; n = n.Parent)
        if (n is BaseTypeDeclarationSyntax b) names.Insert(0, b.Identifier.Text + (b is TypeDeclarationSyntax { TypeParameterList: { } tpl } ? "`" + tpl.Parameters.Count : ""));
        else if (n is BaseNamespaceDeclarationSyntax ns) names.Insert(0, ns.Name.ToString());
    var fileNs = td.SyntaxTree.GetRoot().DescendantNodes().OfType<FileScopedNamespaceDeclarationSyntax>().FirstOrDefault();
    if (fileNs is not null && !td.Ancestors().Contains(fileNs)) names.Insert(0, fileNs.Name.ToString());
    return string.Join(".", names);
}
var allTrees = srcD3.SyntaxTrees.Concat(srcMaui.SyntaxTrees).ToList();
var publicTypeKeys = new HashSet<string>(StringComparer.Ordinal);
foreach (var tree in allTrees)
    foreach (var td in tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
        if (td.Modifiers.Any(SyntaxKind.PublicKeyword) || (td.Modifiers.Any(SyntaxKind.ProtectedKeyword) && !td.Modifiers.Any(SyntaxKind.PrivateKeyword)))
            publicTypeKeys.Add(TypeKey(td));
bool TypeChainPublic(SyntaxNode? n)
{
    for (; n is not null; n = n.Parent)
        if (n is BaseTypeDeclarationSyntax b && !publicTypeKeys.Contains(TypeKey(b))) return false;
    return true;
}
int syntaxCount = 0;
var perFile = new Dictionary<string, int>(StringComparer.Ordinal);
void PF(SyntaxNode n, int k) { var f = n.SyntaxTree.FilePath; if (f.StartsWith('<')) return; f = Rel(f); perFile[f] = perFile.GetValueOrDefault(f) + k; }
var countedTypes = new HashSet<string>(StringComparer.Ordinal);
foreach (var tree in allTrees)
{
    foreach (var node in tree.GetRoot().DescendantNodes())
    {
        if (node is BaseTypeDeclarationSyntax td)
        {
            if (TypeChainPublic(td) && countedTypes.Add(TypeKey(td))) syntaxCount++;
            if (td is RecordDeclarationSyntax { ParameterList: { } pl } && TypeChainPublic(td)) { syntaxCount += pl.Parameters.Count; PF(td, pl.Parameters.Count); }
            // a primary constructor is declared by the parameter list, not a member declaration
            if (td is TypeDeclarationSyntax { ParameterList: { } ppl } && TypeChainPublic(td)) { syntaxCount++; PF(td, 1); }
            continue;
        }
        if (node is DelegateDeclarationSyntax dd)
        {
            if ((dd.Modifiers.Any(SyntaxKind.PublicKeyword) || dd.Modifiers.Any(SyntaxKind.ProtectedKeyword)) && TypeChainPublic(dd.Parent)) syntaxCount++;
            continue;
        }
        if (node is EnumMemberDeclarationSyntax em) { if (TypeChainPublic(em.Parent)) { syntaxCount++; PF(em, 1); } continue; }
        if (node is not MemberDeclarationSyntax md || node is BaseNamespaceDeclarationSyntax) continue;
        if (!IsPublicSyntax(md) || !TypeChainPublic(md.Parent)) continue;
        if (md.Parent is TypeDeclarationSyntax { } owner && owner.Modifiers.Any(SyntaxKind.SealedKeyword) && !md.Modifiers.Any(SyntaxKind.PublicKeyword)) continue;
        int k = md is BaseFieldDeclarationSyntax fd ? fd.Declaration.Variables.Count : 1;
        syntaxCount += k;
        PF(md, k);
    }
}
static bool IsPublicSyntax(MemberDeclarationSyntax md)
{
    var mods = md.Modifiers;
    if (mods.Any(SyntaxKind.PrivateKeyword)) return false; // private / private protected
    if (mods.Any(SyntaxKind.PublicKeyword) || mods.Any(SyntaxKind.ProtectedKeyword)) return true;
    return md.Parent is InterfaceDeclarationSyntax && md is not BaseTypeDeclarationSyntax && md is not ConstructorDeclarationSyntax;
}

// ---------- display formats ----------
var miscOpts = SymbolDisplayMiscellaneousOptions.UseSpecialTypes
    | SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier
    | SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers
    | SymbolDisplayMiscellaneousOptions.AllowDefaultLiteral;
var memberFmt = new SymbolDisplayFormat(
    globalNamespaceStyle: SymbolDisplayGlobalNamespaceStyle.Omitted,
    typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypes,
    genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters | SymbolDisplayGenericsOptions.IncludeTypeConstraints | SymbolDisplayGenericsOptions.IncludeVariance,
    memberOptions: SymbolDisplayMemberOptions.IncludeParameters | SymbolDisplayMemberOptions.IncludeType | SymbolDisplayMemberOptions.IncludeModifiers
        | SymbolDisplayMemberOptions.IncludeAccessibility | SymbolDisplayMemberOptions.IncludeRef | SymbolDisplayMemberOptions.IncludeConstantValue,
    delegateStyle: SymbolDisplayDelegateStyle.NameAndSignature,
    extensionMethodStyle: SymbolDisplayExtensionMethodStyle.StaticMethod,
    parameterOptions: SymbolDisplayParameterOptions.IncludeType | SymbolDisplayParameterOptions.IncludeName | SymbolDisplayParameterOptions.IncludeDefaultValue
        | SymbolDisplayParameterOptions.IncludeParamsRefOut | SymbolDisplayParameterOptions.IncludeExtensionThis,
    propertyStyle: SymbolDisplayPropertyStyle.NameOnly,
    kindOptions: SymbolDisplayKindOptions.IncludeMemberKeyword,
    miscellaneousOptions: miscOpts);
var typeNameFmt = new SymbolDisplayFormat(
    globalNamespaceStyle: SymbolDisplayGlobalNamespaceStyle.Omitted,
    typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypes,
    genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters | SymbolDisplayGenericsOptions.IncludeVariance,
    miscellaneousOptions: miscOpts);
var typeRefFmt = new SymbolDisplayFormat(
    globalNamespaceStyle: SymbolDisplayGlobalNamespaceStyle.Omitted,
    typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypes,
    genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
    miscellaneousOptions: miscOpts);

// ---------- walk the compiled assemblies ----------
var types = new List<JsonObject>();
var stats = new Dictionary<string, int>();
void Count(string k) => stats[k] = stats.GetValueOrDefault(k) + 1;

foreach (var asm in new[] { d3Asm, mauiAsm })
    WalkNs(asm.GlobalNamespace, asm);

void WalkNs(INamespaceSymbol ns, IAssemblySymbol asm)
{
    foreach (var m in ns.GetMembers())
    {
        if (m is INamespaceSymbol n) WalkNs(n, asm);
        else if (m is INamedTypeSymbol t && IsVisible(t)) WalkType(t, asm);
    }
}

void WalkType(INamedTypeSymbol t, IAssemblySymbol asm)
{
    var id = t.GetDocumentationCommentId()!;
    var o = new JsonObject
    {
        ["id"] = id,
        ["name"] = t.ToDisplayString(typeNameFmt),
        ["metadataName"] = t.MetadataName,
        ["simpleName"] = t.Name,
        ["arity"] = t.Arity,
        ["kind"] = TypeKindName(t),
        ["namespace"] = t.ContainingNamespace.ToDisplayString(),
        ["assembly"] = asm.Name,
        ["containingType"] = t.ContainingType?.GetDocumentationCommentId(),
        ["signature"] = Parts(TypeSignatureParts(t)),
        ["doc"] = DocXml(t),
        ["obsolete"] = Obsolete(t),
        ["isStatic"] = t.IsStatic,
    };
    var locs = srcTypeLocs.GetValueOrDefault(id) ?? [];
    o["locations"] = new JsonArray(locs.Select(l => (JsonNode)new JsonObject { ["file"] = l.File, ["line"] = l.Line }).ToArray());
    Count("types");
    var members = new JsonArray();
    foreach (var m in t.GetMembers().OrderBy(m => m.Name, StringComparer.Ordinal))
    {
        if (m is INamedTypeSymbol nt) { if (IsVisible(nt)) WalkType(nt, asm); continue; }
        if (!Keep(m)) continue;
        var mid = m.GetDocumentationCommentId()!;
        if (srcImplicit.Contains(mid) && !(m is IMethodSymbol { MethodKind: MethodKind.Constructor } ctor && !IsRecordCopyCtor(ctor)))
        { Count("skippedImplicit"); continue; }
        var mo = new JsonObject
        {
            ["id"] = mid,
            ["name"] = m.Name,
            ["kind"] = MemberKindName(m),
            ["isStatic"] = m.IsStatic,
            ["accessibility"] = m.DeclaredAccessibility.ToString(),
            ["signature"] = Parts(MemberSignatureParts(m)),
            ["doc"] = DocXml(m),
            ["obsolete"] = Obsolete(m),
            ["implicit"] = srcImplicit.Contains(mid),
        };
        if (srcLoc.TryGetValue(mid, out var loc)) { mo["file"] = loc.File; mo["line"] = loc.Line; }
        if (m is IMethodSymbol ms)
        {
            mo["params"] = new JsonArray(ms.Parameters.Select(p => (JsonNode)p.Name).ToArray());
            mo["typeParams"] = new JsonArray(ms.TypeParameters.Select(p => (JsonNode)p.Name).ToArray());
            if (ms.IsExtensionMethod && ms.Parameters.Length > 0)
            {
                var pt = ms.Parameters[0].Type;
                mo["extends"] = pt is INamedTypeSymbol pnt ? pnt.OriginalDefinition.GetDocumentationCommentId() : pt.ToDisplayString(typeRefFmt);
                mo["extendsName"] = pt.ToDisplayString(typeRefFmt);
            }
        }
        else if (m is IPropertySymbol ps)
            mo["params"] = new JsonArray(ps.Parameters.Select(p => (JsonNode)p.Name).ToArray());
        Count("members");
        members.Add(mo);
    }
    o["members"] = members;
    types.Add(o);
}

bool IsRecordCopyCtor(IMethodSymbol c) =>
    c.ContainingType.IsRecord && c.Parameters.Length == 1 && SymbolEqualityComparer.Default.Equals(c.Parameters[0].Type.OriginalDefinition, c.ContainingType.OriginalDefinition);

static bool IsVisibleAcc(Accessibility a) => a is Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal;
static bool IsVisible(INamedTypeSymbol t)
{
    for (ISymbol? s = t; s is INamedTypeSymbol x; s = x.ContainingType)
        if (!IsVisibleAcc(x.DeclaredAccessibility)) return false;
    return true;
}
static bool Keep(ISymbol m)
{
    if (m is INamedTypeSymbol) return false;
    if (!IsVisibleAcc(m.DeclaredAccessibility)) return false;
    if (m.ContainingType is { } ct && !IsVisible(ct)) return false;
    // protected members of sealed types / structs are not reachable
    if (m.DeclaredAccessibility != Accessibility.Public && m.ContainingType is { IsSealed: true } or { TypeKind: TypeKind.Struct }) return false;
    switch (m)
    {
        case IMethodSymbol ms:
            return ms.MethodKind is MethodKind.Ordinary or MethodKind.Constructor or MethodKind.UserDefinedOperator or MethodKind.Conversion;
        case IFieldSymbol f:
            return !f.IsImplicitlyDeclared && f.CanBeReferencedByName;
        case IPropertySymbol:
        case IEventSymbol:
            return true;
    }
    return false;
}

string TypeKindName(INamedTypeSymbol t) => t.TypeKind switch
{
    TypeKind.Class when t.IsRecord => "record",
    TypeKind.Struct when t.IsRecord => "record struct",
    TypeKind.Class => "class",
    TypeKind.Struct => "struct",
    TypeKind.Interface => "interface",
    TypeKind.Enum => "enum",
    TypeKind.Delegate => "delegate",
    _ => t.TypeKind.ToString().ToLowerInvariant(),
};

string MemberKindName(ISymbol m) => m switch
{
    IMethodSymbol { MethodKind: MethodKind.Constructor } => "constructor",
    IMethodSymbol { MethodKind: MethodKind.UserDefinedOperator } => "operator",
    IMethodSymbol { MethodKind: MethodKind.Conversion } => "conversion",
    IMethodSymbol { IsExtensionMethod: true } => "extension",
    IMethodSymbol => "method",
    IPropertySymbol { IsIndexer: true } => "indexer",
    IPropertySymbol => "property",
    IFieldSymbol { ContainingType.TypeKind: TypeKind.Enum } => "enum value",
    IFieldSymbol { IsConst: true } => "constant",
    IFieldSymbol => "field",
    IEventSymbol => "event",
    _ => m.Kind.ToString().ToLowerInvariant(),
};

List<SymbolDisplayPart> TypeSignatureParts(INamedTypeSymbol t)
{
    var parts = new List<SymbolDisplayPart>();
    void Kw(string s) { parts.Add(new SymbolDisplayPart(SymbolDisplayPartKind.Keyword, null, s)); Sp(); }
    void Sp() => parts.Add(new SymbolDisplayPart(SymbolDisplayPartKind.Space, null, " "));
    void Pu(string s) => parts.Add(new SymbolDisplayPart(SymbolDisplayPartKind.Punctuation, null, s));
    Kw(t.DeclaredAccessibility == Accessibility.Public ? "public" : "protected");
    if (t.TypeKind == TypeKind.Delegate)
    {
        var inv = t.DelegateInvokeMethod!;
        Kw("delegate");
        parts.AddRange(inv.ReturnType.ToDisplayParts(typeRefFmt));
        if (inv.ReturnType.NullableAnnotation == NullableAnnotation.Annotated && inv.ReturnType.IsReferenceType && !parts[^1].ToString().EndsWith('?')) Pu("?");
        Sp();
        parts.AddRange(t.ToDisplayParts(typeNameFmt));
        Pu("(");
        for (int i = 0; i < inv.Parameters.Length; i++)
        {
            if (i > 0) { Pu(","); Sp(); }
            parts.AddRange(inv.Parameters[i].ToDisplayParts(memberFmt));
        }
        Pu(")");
        AddConstraints(parts, t.TypeParameters);
        Pu(";");
        return parts;
    }
    if (t.IsStatic) Kw("static");
    else if (t.TypeKind == TypeKind.Class && t.IsAbstract) Kw("abstract");
    else if (t.TypeKind == TypeKind.Class && t.IsSealed) Kw("sealed");
    if (t.TypeKind == TypeKind.Struct && t.IsReadOnly) Kw("readonly");
    if (t.TypeKind == TypeKind.Struct && t.IsRefLikeType) Kw("ref");
    Kw(t.TypeKind switch
    {
        TypeKind.Class when t.IsRecord => "record",
        TypeKind.Struct when t.IsRecord => "record struct",
        TypeKind.Class => "class",
        TypeKind.Struct => "struct",
        TypeKind.Interface => "interface",
        TypeKind.Enum => "enum",
        _ => "class",
    });
    parts.AddRange(t.ToDisplayParts(typeNameFmt));
    var bases = new List<ITypeSymbol>();
    if (t.TypeKind == TypeKind.Enum)
    {
        if (t.EnumUnderlyingType is { SpecialType: not SpecialType.System_Int32 } u) bases.Add(u);
    }
    else
    {
        if (t.BaseType is { } b && b.SpecialType is not (SpecialType.System_Object or SpecialType.System_ValueType)) bases.Add(b);
        bases.AddRange(t.Interfaces);
    }
    for (int i = 0; i < bases.Count; i++)
    {
        Pu(i == 0 ? " : " : ", ");
        parts.AddRange(bases[i].ToDisplayParts(typeRefFmt));
    }
    AddConstraints(parts, t.TypeParameters);
    return parts;
}

void AddConstraints(List<SymbolDisplayPart> parts, ImmutableArray<ITypeParameterSymbol> tps)
{
    foreach (var tp in tps)
    {
        var cs = new List<List<SymbolDisplayPart>>();
        static List<SymbolDisplayPart> K(string s) => [new(SymbolDisplayPartKind.Keyword, null, s)];
        if (tp.HasReferenceTypeConstraint) cs.Add(K(tp.ReferenceTypeConstraintNullableAnnotation == NullableAnnotation.Annotated ? "class?" : "class"));
        if (tp.HasUnmanagedTypeConstraint) cs.Add(K("unmanaged"));
        else if (tp.HasValueTypeConstraint) cs.Add(K("struct"));
        if (tp.HasNotNullConstraint) cs.Add(K("notnull"));
        foreach (var ct in tp.ConstraintTypes) cs.Add(ct.ToDisplayParts(typeRefFmt).ToList());
        if (tp.HasConstructorConstraint) cs.Add(K("new()"));
        if (tp.AllowsRefLikeType) cs.Add(K("allows ref struct"));
        if (cs.Count == 0) continue;
        parts.Add(new SymbolDisplayPart(SymbolDisplayPartKind.Space, null, " "));
        parts.Add(new SymbolDisplayPart(SymbolDisplayPartKind.Keyword, null, "where"));
        parts.Add(new SymbolDisplayPart(SymbolDisplayPartKind.Space, null, " "));
        parts.Add(new SymbolDisplayPart(SymbolDisplayPartKind.TypeParameterName, tp, tp.Name));
        parts.Add(new SymbolDisplayPart(SymbolDisplayPartKind.Punctuation, null, " : "));
        for (int i = 0; i < cs.Count; i++)
        {
            if (i > 0) parts.Add(new SymbolDisplayPart(SymbolDisplayPartKind.Punctuation, null, ", "));
            parts.AddRange(cs[i]);
        }
    }
}

List<SymbolDisplayPart> MemberSignatureParts(ISymbol m)
{
    var parts = m.ToDisplayParts(memberFmt).ToList();
    if (m is IPropertySymbol p)
    {
        var acc = new List<string>();
        if (p.GetMethod is { } g && IsVisibleAcc(g.DeclaredAccessibility))
            acc.Add((g.DeclaredAccessibility != p.DeclaredAccessibility ? AccKw(g.DeclaredAccessibility) + " " : "") + "get;");
        if (p.SetMethod is { } s && IsVisibleAcc(s.DeclaredAccessibility))
            acc.Add((s.DeclaredAccessibility != p.DeclaredAccessibility ? AccKw(s.DeclaredAccessibility) + " " : "") + (s.IsInitOnly ? "init;" : "set;"));
        parts.Add(new SymbolDisplayPart(SymbolDisplayPartKind.Punctuation, null, " { "));
        for (int i = 0; i < acc.Count; i++)
        {
            if (i > 0) parts.Add(new SymbolDisplayPart(SymbolDisplayPartKind.Space, null, " "));
            parts.Add(new SymbolDisplayPart(SymbolDisplayPartKind.Keyword, null, acc[i].TrimEnd(';')));
            parts.Add(new SymbolDisplayPart(SymbolDisplayPartKind.Punctuation, null, ";"));
        }
        parts.Add(new SymbolDisplayPart(SymbolDisplayPartKind.Punctuation, null, " }"));
    }
    return parts;
}
static string AccKw(Accessibility a) => a switch
{
    Accessibility.Public => "public",
    Accessibility.Protected => "protected",
    Accessibility.ProtectedOrInternal => "protected internal",
    _ => a.ToString().ToLowerInvariant(),
};

JsonArray Parts(IEnumerable<SymbolDisplayPart> parts)
{
    var arr = new JsonArray();
    foreach (var p in parts)
    {
        var item = new JsonArray { p.ToString(), p.Kind.ToString() };
        if (p.Symbol is INamedTypeSymbol nt && nt.TypeKind != TypeKind.Error)
        {
            var od = nt.OriginalDefinition;
            item.Add(od.GetDocumentationCommentId());
        }
        arr.Add(item);
    }
    return arr;
}

string? Obsolete(ISymbol s)
{
    var a = s.GetAttributes().FirstOrDefault(x => x.AttributeClass?.ToDisplayString() == "System.ObsoleteAttribute");
    if (a is null) return null;
    return a.ConstructorArguments.Length > 0 ? a.ConstructorArguments[0].Value as string ?? "" : "";
}

// ---------- docs, with <inheritdoc> expanded ----------
string? DocXml(ISymbol s) => ExpandedDoc(s, 0)?.ToString(SaveOptions.DisableFormatting);

XElement? ExpandedDoc(ISymbol s, int depth)
{
    var raw = s.GetDocumentationCommentXml(expandIncludes: true);
    if (string.IsNullOrWhiteSpace(raw)) return null;
    XElement el;
    try { el = XElement.Parse(raw, LoadOptions.PreserveWhitespace); }
    catch { return null; }
    var inh = el.Descendants("inheritdoc").ToList();
    if (inh.Count == 0 || depth > 8) return el;
    foreach (var i in inh)
    {
        ISymbol? src = null;
        var cref = (string?)i.Attribute("cref");
        if (cref is not null)
            src = DocumentationCommentId.GetFirstSymbolForDeclarationId(cref, metaComp);
        else
            src = InheritSource(s);
        XElement? from = src is null ? null : ExpandedDoc(src, depth + 1);
        bool topLevel = i.Parent == el;
        i.Remove();
        if (from is null) continue;
        if (!topLevel) { continue; }
        foreach (var child in from.Elements())
        {
            string tag = child.Name.LocalName;
            bool exists = tag is "param" or "typeparam" or "exception"
                ? el.Elements(tag).Any(e => (string?)e.Attribute("name") == (string?)child.Attribute("name") && (string?)e.Attribute("cref") == (string?)child.Attribute("cref"))
                : el.Elements(tag).Any();
            if (!exists) el.Add(new XElement(child));
        }
    }
    return el;
}

ISymbol? InheritSource(ISymbol s)
{
    switch (s)
    {
        case IMethodSymbol { OverriddenMethod: { } om }: return om;
        case IPropertySymbol { OverriddenProperty: { } op }: return op;
        case IEventSymbol { OverriddenEvent: { } oe }: return oe;
        case INamedTypeSymbol t:
            if (t.BaseType is { SpecialType: not SpecialType.System_Object } bt) return bt;
            return t.Interfaces.FirstOrDefault();
    }
    if (s.ContainingType is { } ct)
        foreach (var itf in ct.AllInterfaces)
            foreach (var im in itf.GetMembers())
                if (SymbolEqualityComparer.Default.Equals(ct.FindImplementationForInterfaceMember(im), s)) return im;
    return null;
}

// ---------- output ----------
var dumpIds = new HashSet<string>(StringComparer.Ordinal);
foreach (var t in types)
{
    dumpIds.Add((string)t["id"]!);
    foreach (var m in t["members"]!.AsArray()) if (!(bool)m!["implicit"]!) dumpIds.Add((string)m["id"]!);
}
var onlySrc = srcPublicIds.Except(dumpIds).Where(id => !srcImplicit.Contains(id)).OrderBy(x => x).ToList();
var onlyDump = dumpIds.Except(srcPublicIds).OrderBy(x => x).ToList();

var result = new JsonObject
{
    ["generator"] = "tools/site/api/ApiDump",
    ["assemblies"] = new JsonArray(new[] { d3Asm, mauiAsm }.Select(a => (JsonNode)new JsonObject { ["name"] = a.Name, ["version"] = a.Identity.Version.ToString() }).ToArray()),
    ["stats"] = new JsonObject
    {
        ["types"] = stats.GetValueOrDefault("types"),
        ["members"] = stats.GetValueOrDefault("members"),
        ["skippedImplicit"] = stats.GetValueOrDefault("skippedImplicit"),
        ["sourcePublicSymbols"] = srcPublicIds.Count,
        ["syntaxPublicDeclarations"] = syntaxCount,
        ["syntaxPublicMembersPerFile"] = new JsonObject(perFile.OrderBy(kv => kv.Key, StringComparer.Ordinal).Select(kv => KeyValuePair.Create(kv.Key, (JsonNode?)kv.Value))),
        ["inSourceNotInDump"] = new JsonArray(onlySrc.Select(x => (JsonNode)x).ToArray()),
        ["inDumpNotInSource"] = new JsonArray(onlyDump.Select(x => (JsonNode)x).ToArray()),
    },
    ["types"] = new JsonArray(types.OrderBy(t => (string)t["id"]!, StringComparer.Ordinal).Select(t => (JsonNode)t).ToArray()),
};
Directory.CreateDirectory(Path.GetDirectoryName(outPath)!);
File.WriteAllText(outPath, result.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }) + "\n");
Console.WriteLine($"types={stats.GetValueOrDefault("types")} members={stats.GetValueOrDefault("members")} skippedImplicit={stats.GetValueOrDefault("skippedImplicit")} " +
                  $"sourcePublic={srcPublicIds.Count} syntaxPublic={syntaxCount} inSourceNotInDump={onlySrc.Count} inDumpNotInSource={onlyDump.Count}");

static Dictionary<string, string> ParseArgs(string[] a)
{
    var d = new Dictionary<string, string>();
    for (int i = 0; i + 1 < a.Length; i += 2) d[a[i]] = a[i + 1];
    foreach (var k in new[] { "--root", "--bin", "--assets", "--usings", "--maui-usings", "--out" })
        if (!d.ContainsKey(k)) throw new ArgumentException("missing " + k);
    return d;
}

/// <summary>Reads a compiler-generated XML doc file (Roslyn's XmlDocumentationProvider lives in the Workspaces package).</summary>
sealed class XmlDocs : DocumentationProvider
{
    private readonly string path;
    private readonly Dictionary<string, string> map = new(StringComparer.Ordinal);
    public XmlDocs(string path)
    {
        this.path = path;
        var doc = XDocument.Load(path, LoadOptions.PreserveWhitespace);
        foreach (var m in doc.Descendants("member"))
            if ((string?)m.Attribute("name") is { } name) map[name] = m.ToString(SaveOptions.DisableFormatting);
    }
    protected override string? GetDocumentationForSymbol(string documentationMemberID, System.Globalization.CultureInfo preferredCulture, CancellationToken cancellationToken = default)
        => map.GetValueOrDefault(documentationMemberID);
    public override bool Equals(object? obj) => obj is XmlDocs o && o.path == path;
    public override int GetHashCode() => path.GetHashCode(StringComparison.Ordinal);
}
