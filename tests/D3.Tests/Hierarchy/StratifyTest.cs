// Port of d3-hierarchy/test/stratify-test.js
// Expected trees transcribed mechanically from the upstream file by .work/Hierarchy/gen-stratify.mjs.
using static D3Net.Tests.HierarchyTestUtil;

namespace D3Net.Tests;

public class HierarchyStratifyTest
{
    // it("stratify() has the expected defaults", ...)
    [Fact]
    public void Stratify_has_the_expected_defaults()
    {
        var s = D3.Stratify();
        Assert.Equal("foo", s.Id()!(O(("id", "foo")), 0, []));
        Assert.Equal("bar", s.ParentId()!(O(("parentId", "bar")), 0, []));
    }

    // it("stratify(data) returns the root node", ...)
    [Fact]
    public void Stratify_returns_the_root_node()
    {
        var s = D3.Stratify();
        var root = s.Invoke(new object?[]
        {
            O(("id", "a")),
            O(("id", "aa"), ("parentId", "a")),
            O(("id", "ab"), ("parentId", "a")),
            O(("id", "aaa"), ("parentId", "aa"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("a", 0, 2, O(("id", "a")),
                N("aa", 1, 1, O(("id", "aa"), ("parentId", "a")),
                    N("aaa", 2, 0, O(("id", "aaa"), ("parentId", "aa")))),
                N("ab", 1, 0, O(("id", "ab"), ("parentId", "a")))));
    }

    // it("stratify(data) does not require the data to be in topological order", ...)
    [Fact]
    public void Stratify_does_not_require_the_data_to_be_in_topological_order()
    {
        var s = D3.Stratify();
        var root = s.Invoke(new object?[]
        {
            O(("id", "aaa"), ("parentId", "aa")),
            O(("id", "aa"), ("parentId", "a")),
            O(("id", "ab"), ("parentId", "a")),
            O(("id", "a"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("a", 0, 2, O(("id", "a")),
                N("aa", 1, 1, O(("id", "aa"), ("parentId", "a")),
                    N("aaa", 2, 0, O(("id", "aaa"), ("parentId", "aa")))),
                N("ab", 1, 0, O(("id", "ab"), ("parentId", "a")))));
    }

    // it("stratify(data) preserves the input order of siblings", ...)
    [Fact]
    public void Stratify_preserves_the_input_order_of_siblings()
    {
        var s = D3.Stratify();
        var root = s.Invoke(new object?[]
        {
            O(("id", "aaa"), ("parentId", "aa")),
            O(("id", "ab"), ("parentId", "a")),
            O(("id", "aa"), ("parentId", "a")),
            O(("id", "a"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("a", 0, 2, O(("id", "a")),
                N("ab", 1, 0, O(("id", "ab"), ("parentId", "a"))),
                N("aa", 1, 1, O(("id", "aa"), ("parentId", "a")),
                    N("aaa", 2, 0, O(("id", "aaa"), ("parentId", "aa"))))));
    }

    // it("stratify(data) accepts an iterable", ...)
    [Fact]
    public void Stratify_accepts_an_iterable()
    {
        var s = D3.Stratify();
        var root = s.Invoke(new HashSet<object?>(new object?[]
        {
            O(("id", "aaa"), ("parentId", "aa")),
            O(("id", "ab"), ("parentId", "a")),
            O(("id", "aa"), ("parentId", "a")),
            O(("id", "a"))
        }));
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("a", 0, 2, O(("id", "a")),
                N("ab", 1, 0, O(("id", "ab"), ("parentId", "a"))),
                N("aa", 1, 1, O(("id", "aa"), ("parentId", "a")),
                    N("aaa", 2, 0, O(("id", "aaa"), ("parentId", "aa"))))));
    }

    // it("stratify(data) treats an empty parentId as the root", ...)
    [Fact]
    public void Stratify_treats_an_empty_parentId_as_the_root()
    {
        var s = D3.Stratify();
        var root = s.Invoke(new object?[]
        {
            O(("id", "a"), ("parentId", "")),
            O(("id", "aa"), ("parentId", "a")),
            O(("id", "ab"), ("parentId", "a")),
            O(("id", "aaa"), ("parentId", "aa"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("a", 0, 2, O(("id", "a"), ("parentId", "")),
                N("aa", 1, 1, O(("id", "aa"), ("parentId", "a")),
                    N("aaa", 2, 0, O(("id", "aaa"), ("parentId", "aa")))),
                N("ab", 1, 0, O(("id", "ab"), ("parentId", "a")))));
    }

    // it("stratify(data) does not treat a falsy but non-empty parentId as the root", ...)
    [Fact]
    public void Stratify_does_not_treat_a_falsy_but_non_empty_parentId_as_the_root()
    {
        var s = D3.Stratify();
        var root = s.Invoke(new object?[]
        {
            O(("id", 0.0), ("parentId", null)),
            O(("id", 1.0), ("parentId", 0.0)),
            O(("id", 2.0), ("parentId", 0.0))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("0", 0, 1, O(("id", 0.0), ("parentId", null)),
                N("1", 1, 0, O(("id", 1.0), ("parentId", 0.0))),
                N("2", 1, 0, O(("id", 2.0), ("parentId", 0.0)))));
    }

    // it("stratify(data) throws an error if the data does not have a single root", ...)
    [Fact]
    public void Stratify_throws_an_error_if_the_data_does_not_have_a_single_root()
    {
        var s = D3.Stratify();
        AssertThrows("multiple roots", () => s.Invoke([O(("id", "a")), O(("id", "b"))]));
        AssertThrows("no root", () => s.Invoke([O(("id", "a"), ("parentId", "a"))]));
        AssertThrows("no root", () => s.Invoke([O(("id", "a"), ("parentId", "b")), O(("id", "b"), ("parentId", "a"))]));
    }

    // it("stratify(data) throws an error if the hierarchy is cyclical", ...)
    [Fact]
    public void Stratify_throws_an_error_if_the_hierarchy_is_cyclical()
    {
        var s = D3.Stratify();
        AssertThrows("cycle", () => s.Invoke([O(("id", "root")), O(("id", "a"), ("parentId", "a"))]));
        AssertThrows("cycle", () => s.Invoke([O(("id", "root")), O(("id", "a"), ("parentId", "b")), O(("id", "b"), ("parentId", "a"))]));
    }

    // it("stratify(data) throws an error if multiple parents have the same id", ...)
    [Fact]
    public void Stratify_throws_an_error_if_multiple_parents_have_the_same_id()
    {
        var s = D3.Stratify();
        AssertThrows("ambiguous: b", () => s.Invoke([O(("id", "a")), O(("id", "b"), ("parentId", "a")), O(("id", "b"), ("parentId", "a")), O(("id", "c"), ("parentId", "b"))]));
    }

    // it("stratify(data) throws an error if the specified parent is not found", ...)
    [Fact]
    public void Stratify_throws_an_error_if_the_specified_parent_is_not_found()
    {
        var s = D3.Stratify();
        AssertThrows("missing: c", () => s.Invoke([O(("id", "a")), O(("id", "b"), ("parentId", "c"))]));
    }

    // it("stratify(data) allows the id to be undefined for leaf nodes", ...)
    [Fact]
    public void Stratify_allows_the_id_to_be_undefined_for_leaf_nodes()
    {
        var s = D3.Stratify();
        var root = s.Invoke(new object?[]
        {
            O(("id", "a")),
            O(("parentId", "a")),
            O(("parentId", "a"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("a", 0, 1, O(("id", "a")),
                N(null, 1, 0, O(("parentId", "a"))),
                N(null, 1, 0, O(("parentId", "a")))));
    }

    // it("stratify(data) allows the id to be non-unique for leaf nodes", ...)
    [Fact]
    public void Stratify_allows_the_id_to_be_non_unique_for_leaf_nodes()
    {
        var s = D3.Stratify();
        var root = s.Invoke(new object?[]
        {
            O(("id", "a"), ("parentId", null)),
            O(("id", "b"), ("parentId", "a")),
            O(("id", "b"), ("parentId", "a"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("a", 0, 1, O(("id", "a"), ("parentId", null)),
                N("b", 1, 0, O(("id", "b"), ("parentId", "a"))),
                N("b", 1, 0, O(("id", "b"), ("parentId", "a")))));
    }

    // it("stratify(data) coerces the id to a string, if not null and not empty", ...)
    [Fact]
    public void Stratify_coerces_the_id_to_a_string_if_not_null_and_not_empty()
    {
        var s = D3.Stratify();
        Assert.Equal("a", s.Invoke([O(("id", new ToStr("a")))]).Id);
        Assert.Null(s.Invoke([O(("id", ""))]).Id);
        Assert.Null(s.Invoke([O(("id", null))]).Id);
        Assert.Null(s.Invoke([O(("id", null))]).Id); // JS {id: undefined}
        Assert.Null(s.Invoke([O()]).Id);
    }

    // it("stratify(data) allows the id to be undefined for leaf nodes", ...)
    [Fact]
    public void Stratify_allows_the_id_to_be_undefined_for_leaf_nodes_2()
    {
        var s = D3.Stratify();
        var o = O(("parentId", new ToStr("a")));
        var root = s.Invoke([O(("id", "a")), o]);
        AssertTree(root,
            N("a", 0, 1, O(("id", "a")),
                N(null, 1, 0, o)));
    }

    // it("stratify.id(id) observes the specified id function", ...)
    [Fact]
    public void Stratify_id_observes_the_specified_id_function()
    {
        Func<object?, int, IEnumerable<object?>, object?> foo = (d, i, data) => Prop(d, "foo");
        var s = D3.Stratify().Id(foo);
        var root = s.Invoke(new object?[]
        {
            O(("foo", "a")),
            O(("foo", "aa"), ("parentId", "a")),
            O(("foo", "ab"), ("parentId", "a")),
            O(("foo", "aaa"), ("parentId", "aa"))
        });
        Assert.Same(foo, s.Id());
        AssertTree(root,
            N("a", 0, 2, O(("foo", "a")),
                N("aa", 1, 1, O(("foo", "aa"), ("parentId", "a")),
                    N("aaa", 2, 0, O(("foo", "aaa"), ("parentId", "aa")))),
                N("ab", 1, 0, O(("foo", "ab"), ("parentId", "a")))));
    }

    // it("stratify.id(id) tests that id is a function", ...)
    [Fact(Skip = "JS-only: s.id(42) / s.id(\"nope\") pass non-functions; the C# setter only accepts delegates, so this cannot be expressed (it does not compile)")]
    public void Stratify_id_tests_that_id_is_a_function()
    {
        // const s = stratify();
        // assert.throws(() => void s.id(42));
        // assert.throws(() => void s.id("nope"));
    }

    // it("stratify.parentId(id) observes the specified parent id function", ...)
    [Fact]
    public void Stratify_parentId_observes_the_specified_parent_id_function()
    {
        Func<object?, int, IEnumerable<object?>, object?> foo = (d, i, data) => Prop(d, "foo");
        var s = D3.Stratify().ParentId(foo);
        var root = s.Invoke(new object?[]
        {
            O(("id", "a")),
            O(("id", "aa"), ("foo", "a")),
            O(("id", "ab"), ("foo", "a")),
            O(("id", "aaa"), ("foo", "aa"))
        });
        Assert.Same(foo, s.ParentId());
        AssertTree(root,
            N("a", 0, 2, O(("id", "a")),
                N("aa", 1, 1, O(("id", "aa"), ("foo", "a")),
                    N("aaa", 2, 0, O(("id", "aaa"), ("foo", "aa")))),
                N("ab", 1, 0, O(("id", "ab"), ("foo", "a")))));
    }

    // it("stratify.parentId(id) tests that id is a function", ...)
    [Fact(Skip = "JS-only: s.parentId(42) / s.parentId(\"nope\") pass non-functions; the C# setter only accepts delegates, so this cannot be expressed (it does not compile)")]
    public void Stratify_parentId_tests_that_id_is_a_function()
    {
        // const s = stratify();
        // assert.throws(() => void s.parentId(42));
        // assert.throws(() => void s.parentId("nope"));
    }

    // it("stratify.path(path) returns the root node", ...)
    [Fact]
    public void Stratify_path_returns_the_root_node()
    {
        var s = D3.Stratify().Path(d => Prop(d, "path"));
        var root = s.Invoke(new object?[]
        {
            O(("path", "/")),
            O(("path", "/aa")),
            O(("path", "/ab")),
            O(("path", "/aa/aaa"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("/", 0, 2, O(("path", "/")),
                N("/aa", 1, 1, O(("path", "/aa")),
                    N("/aa/aaa", 2, 0, O(("path", "/aa/aaa")))),
                N("/ab", 1, 0, O(("path", "/ab")))));
    }

    // it("stratify.path(path) correctly handles single-character folders", ...)
    [Fact]
    public void Stratify_path_correctly_handles_single_character_folders()
    {
        var s = D3.Stratify().Path(d => Prop(d, "path"));
        var root = s.Invoke(new object?[]
        {
            O(("path", "/")),
            O(("path", "/d")),
            O(("path", "/d/123"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("/", 0, 2, O(("path", "/")),
                N("/d", 1, 1, O(("path", "/d")),
                    N("/d/123", 2, 0, O(("path", "/d/123"))))));
    }

    // it("stratify.path(path) correctly handles empty folders", ...)
    [Fact]
    public void Stratify_path_correctly_handles_empty_folders()
    {
        var s = D3.Stratify().Path(d => Prop(d, "path"));
        var root = s.Invoke(new object?[]
        {
            O(("path", "/")),
            O(("path", "//")),
            O(("path", "///"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("/", 0, 2, O(("path", "/")),
                N("//", 1, 1, O(("path", "//")),
                    N("///", 2, 0, O(("path", "///"))))));
    }

    // it("stratify.path(path) correctly handles single-character folders with trailing slashes", ...)
    [Fact]
    public void Stratify_path_correctly_handles_single_character_folders_with_trailing_slashes()
    {
        var s = D3.Stratify().Path(d => Prop(d, "path"));
        var root = s.Invoke(new object?[]
        {
            O(("path", "/")),
            O(("path", "/d/")),
            O(("path", "/d/123/"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("/", 0, 2, O(("path", "/")),
                N("/d", 1, 1, O(("path", "/d/")),
                    N("/d/123", 2, 0, O(("path", "/d/123/"))))));
    }

    // it("stratify.path(path) correctly handles imputed single-character folders", ...)
    [Fact]
    public void Stratify_path_correctly_handles_imputed_single_character_folders()
    {
        var s = D3.Stratify().Path(d => Prop(d, "path"));
        var root = s.Invoke(new object?[]
        {
            O(("path", "/")),
            O(("path", "/d/123"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("/", 0, 2, O(("path", "/")),
                N("/d", 1, 1, null,
                    N("/d/123", 2, 0, O(("path", "/d/123"))))));
    }

    // it("stratify.path(path) allows slashes to be escaped", ...)
    [Fact]
    public void Stratify_path_allows_slashes_to_be_escaped()
    {
        var s = D3.Stratify().Path(d => Prop(d, "path"));
        var root = s.Invoke(new object?[]
        {
            O(("path", "/")),
            O(("path", "/aa")),
            O(("path", "\\/ab")),
            O(("path", "/aa\\/aaa"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("/", 0, 1, O(("path", "/")),
                N("/aa", 1, 0, O(("path", "/aa"))),
                N("/\\/ab", 1, 0, O(("path", "\\/ab"))),
                N("/aa\\/aaa", 1, 0, O(("path", "/aa\\/aaa")))));
    }

    // it("stratify.path(path) imputes internal nodes", ...)
    [Fact]
    public void Stratify_path_imputes_internal_nodes()
    {
        var s = D3.Stratify().Path(d => Prop(d, "path"));
        var root = s.Invoke(new object?[]
        {
            O(("path", "/aa/aaa")),
            O(("path", "/ab"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("/", 0, 2, null,
                N("/ab", 1, 0, O(("path", "/ab"))),
                N("/aa", 1, 1, null,
                    N("/aa/aaa", 2, 0, O(("path", "/aa/aaa"))))));
    }

    // it("stratify.path(path) allows duplicate leaf paths", ...)
    [Fact]
    public void Stratify_path_allows_duplicate_leaf_paths()
    {
        var s = D3.Stratify().Path(d => Prop(d, "path"));
        var root = s.Invoke(new object?[]
        {
            O(("path", "/aa/aaa"), ("number", 1.0)),
            O(("path", "/aa/aaa"), ("number", 2.0))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("/aa", 0, 1, null,
                N("/aa/aaa", 1, 0, O(("path", "/aa/aaa"), ("number", 1.0))),
                N("/aa/aaa", 1, 0, O(("path", "/aa/aaa"), ("number", 2.0)))));
    }

    // it("stratify.path(path) does not allow duplicate internal paths", ...)
    [Fact]
    public void Stratify_path_does_not_allow_duplicate_internal_paths()
    {
        AssertThrows("ambiguous: /aa", () => D3.Stratify().Path(d => Prop(d, "path")).Invoke(
        [
            O(("path", "/aa")),
            O(("path", "/aa")),
            O(("path", "/aa/aaa")),
            O(("path", "/aa/aaa")),
        ]));
    }

    // it("stratify.path(path) implicitly adds leading slashes", ...)
    [Fact]
    public void Stratify_path_implicitly_adds_leading_slashes()
    {
        var s = D3.Stratify().Path(d => Prop(d, "path"));
        var root = s.Invoke(new object?[]
        {
            O(("path", "")),
            O(("path", "aa")),
            O(("path", "ab")),
            O(("path", "aa/aaa"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("/", 0, 2, O(("path", "")),
                N("/aa", 1, 1, O(("path", "aa")),
                    N("/aa/aaa", 2, 0, O(("path", "aa/aaa")))),
                N("/ab", 1, 0, O(("path", "ab")))));
    }

    // it("stratify.path(path) implicitly trims trailing slashes", ...)
    [Fact]
    public void Stratify_path_implicitly_trims_trailing_slashes()
    {
        var s = D3.Stratify().Path(d => Prop(d, "path"));
        var root = s.Invoke(new object?[]
        {
            O(("path", "/aa/")),
            O(("path", "/ab/")),
            O(("path", "/aa/aaa/"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("/", 0, 2, null,
                N("/aa", 1, 1, O(("path", "/aa/")),
                    N("/aa/aaa", 2, 0, O(("path", "/aa/aaa/")))),
                N("/ab", 1, 0, O(("path", "/ab/")))));
    }

    // it("stratify.path(path) does not trim trailing slashes preceded by a slash", ...)
    [Fact]
    public void Stratify_path_does_not_trim_trailing_slashes_preceded_by_a_slash()
    {
        var s = D3.Stratify().Path(d => Prop(d, "path"));
        var root = s.Invoke(new object?[]
        {
            O(("path", "/aa//")),
            O(("path", "/b"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("/", 0, 3, null,
                N("/b", 1, 0, O(("path", "/b"))),
                N("/aa", 1, 2, null,
                    N("/aa/", 2, 1, null,
                        N("/aa//", 3, 0, O(("path", "/aa//")))))));
    }

    // it("stratify.path(path) does not require the data to be in topological order", ...)
    [Fact]
    public void Stratify_path_does_not_require_the_data_to_be_in_topological_order()
    {
        var s = D3.Stratify().Path(d => Prop(d, "path"));
        var root = s.Invoke(new object?[]
        {
            O(("path", "/aa/aaa")),
            O(("path", "/aa")),
            O(("path", "/ab"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("/", 0, 2, null,
                N("/aa", 1, 1, O(("path", "/aa")),
                    N("/aa/aaa", 2, 0, O(("path", "/aa/aaa")))),
                N("/ab", 1, 0, O(("path", "/ab")))));
    }

    // it("stratify.path(path) preserves the input order of siblings", ...)
    [Fact]
    public void Stratify_path_preserves_the_input_order_of_siblings()
    {
        var s = D3.Stratify().Path(d => Prop(d, "path"));
        var root = s.Invoke(new object?[]
        {
            O(("path", "/ab")),
            O(("path", "/aa")),
            O(("path", "/aa/aaa"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("/", 0, 2, null,
                N("/ab", 1, 0, O(("path", "/ab"))),
                N("/aa", 1, 1, O(("path", "/aa")),
                    N("/aa/aaa", 2, 0, O(("path", "/aa/aaa"))))));
    }

    // it("stratify.path(path) accepts an iterable", ...)
    [Fact]
    public void Stratify_path_accepts_an_iterable()
    {
        var s = D3.Stratify().Path(d => Prop(d, "path"));
        var root = s.Invoke(new HashSet<object?>(new object?[]
        {
            O(("path", "/ab")),
            O(("path", "/aa")),
            O(("path", "/aa/aaa"))
        }));
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("/", 0, 2, null,
                N("/ab", 1, 0, O(("path", "/ab"))),
                N("/aa", 1, 1, O(("path", "/aa")),
                    N("/aa/aaa", 2, 0, O(("path", "/aa/aaa"))))));
    }

    // it("stratify.path(path) coerces paths to strings", ...)
    [Fact]
    public void Stratify_path_coerces_paths_to_strings()
    {
        // JS passes `d => new Path(d.path)` as a second argument to the stratify operator, which ignores it;
        // the paths are therefore plain strings here too. (ExtraHierarchyTest covers ToString coercion of paths.)
        var s = D3.Stratify().Path(d => Prop(d, "path"));
        var root = s.Invoke(new object?[]
        {
            O(("path", "/ab")),
            O(("path", "/aa")),
            O(("path", "/aa/aaa"))
        });
        Assert.IsType<HierarchyNode<object?>>(root);
        AssertTree(root,
            N("/", 0, 2, null,
                N("/ab", 1, 0, O(("path", "/ab"))),
                N("/aa", 1, 1, O(("path", "/aa")),
                    N("/aa/aaa", 2, 0, O(("path", "/aa/aaa"))))));
    }

    /// <summary>A JS object whose toString() returns the given text.</summary>
    private sealed class ToStr(string s)
    {
        public override string ToString() => s;
    }

    private sealed record Expected(string? Id, int Depth, int Height, object? Data, Expected[] Children);

    private static Expected N(string? id, int depth, int height, object? data, params Expected[] children) => new(id, depth, height, data, children);

    private static void AssertThrows(string message, Action f)
    {
        var e = Assert.Throws<InvalidOperationException>(f);
        Assert.Equal(message, e.Message);
    }

    // assert.deepStrictEqual(noparent(root), {...}): own properties id (if set), depth, height, data, children.
    private static void AssertTree(HierarchyNode<object?> node, Expected e)
    {
        Assert.Equal(e.Id, node.Id);
        Assert.Equal(e.Depth, node.Depth);
        Assert.Equal(e.Height, node.Height);
        Assert.Null(node.Value);
        Assert.True(DeepEqual(e.Data, node.Data), $"data of {node.Id}");
        if (e.Children.Length == 0) Assert.Null(node.Children);
        else
        {
            Assert.Equal(e.Children.Length, node.Children!.Count);
            for (var i = 0; i < e.Children.Length; ++i)
            {
                Assert.Same(node, node.Children[i].Parent);
                AssertTree(node.Children[i], e.Children[i]);
            }
        }
        if (e.Depth == 0) Assert.Null(node.Parent);
    }

    private static bool DeepEqual(object? a, object? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is IDictionary<string, object?> da && b is IDictionary<string, object?> db)
            return da.Count == db.Count && da.All(kv => db.TryGetValue(kv.Key, out var v) && DeepEqual(kv.Value, v));
        return Equals(a, b);
    }
}
