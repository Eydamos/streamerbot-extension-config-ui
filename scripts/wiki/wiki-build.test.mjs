import assert from "node:assert/strict";
import { execFileSync } from "node:child_process";
import fs from "node:fs";
import os from "node:os";
import path from "node:path";
import { afterEach, describe, test } from "node:test";

import { buildWiki, formatErrors, syncToWiki } from "./wiki-build.mjs";

const tempDirs = [];

afterEach(() => {
    for (const dir of tempDirs.splice(0)) {
        fs.rmSync(dir, { recursive: true, force: true });
    }
});

function makeDir() {
    const dir = fs.mkdtempSync(path.join(os.tmpdir(), "wiki-test-"));
    tempDirs.push(dir);
    return dir;
}

// Writes a file tree ({ "a/b.txt": "content" }) below dir.
function writeTree(dir, tree) {
    for (const [name, content] of Object.entries(tree)) {
        const file = path.join(dir, name);
        fs.mkdirSync(path.dirname(file), { recursive: true });
        fs.writeFileSync(file, content);
    }
}

function readTree(dir, prefix = "") {
    const result = {};
    for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
        const relative = prefix + entry.name;
        if (entry.isDirectory()) {
            Object.assign(
                result,
                readTree(path.join(dir, entry.name), relative + "/"),
            );
        } else {
            result[relative] = fs.readFileSync(
                path.join(dir, entry.name),
                "utf8",
            );
        }
    }
    return result;
}

const basePages = {
    "Home.md": "# Home\n\nWelcome.\n",
    "_Sidebar.md": "- [Home](Home)\n",
};

// Builds a wiki from the given source files and examples. Returns the result plus the output tree.
function build(source, examples = {}) {
    const sourceDir = makeDir();
    const examplesDir = makeDir();
    const outDir = path.join(makeDir(), "out");
    writeTree(sourceDir, source);
    writeTree(examplesDir, examples);
    const result = buildWiki({ sourceDir, examplesDir, outDir });
    return {
        ...result,
        outDir,
        output: fs.existsSync(outDir) ? readTree(outDir) : null,
    };
}

function messages(result) {
    return result.errors.map((error) => error.message);
}

describe("includes", () => {
    const example = [
        "namespace Demo;",
        "",
        "public static class Quickstart",
        "{",
        "    // region wiki:quickstart",
        "    public static int Answer()",
        "    {",
        "        return 42;",
        "    }",
        "    // endregion",
        "}",
        "",
    ].join("\n");

    test("replaces the marker with the dedented region content", () => {
        const result = build(
            {
                ...basePages,
                "Guide.md":
                    "```csharp\n<!-- include: Quickstart.cs#quickstart -->\n```\n",
                "_Sidebar.md": "- [Home](Home)\n- [Guide](Guide)\n",
            },
            { "Quickstart.cs": example },
        );

        assert.deepEqual(result.errors, []);
        assert.equal(
            result.output["Guide.md"],
            "```csharp\npublic static int Answer()\n{\n    return 42;\n}\n```\n",
        );
    });

    test("keeps the region markers out of the snippet", () => {
        const result = build(
            {
                ...basePages,
                "Guide.md": "<!-- include: Quickstart.cs#quickstart -->\n",
                "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
            },
            { "Quickstart.cs": example },
        );

        assert.ok(!result.output["Guide.md"].includes("region"));
    });

    test("resolves several includes in one page", () => {
        const twoRegions = [
            "// region wiki:one",
            "int a = 1;",
            "// endregion",
            "// region wiki:two",
            "int b = 2;",
            "// endregion",
        ].join("\n");
        const result = build(
            {
                ...basePages,
                "Guide.md":
                    "<!-- include: X.cs#one -->\ntext\n<!-- include: X.cs#two -->\n",
                "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
            },
            { "X.cs": twoRegions },
        );

        assert.equal(
            result.output["Guide.md"],
            "int a = 1;\ntext\nint b = 2;\n",
        );
    });

    test("reports a missing example file", () => {
        const result = build({
            ...basePages,
            "Guide.md": "<!-- include: Missing.cs#x -->\n",
            "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
        });

        assert.equal(result.errors.length, 1);
        assert.match(result.errors[0].message, /Missing\.cs/);
        assert.equal(result.errors[0].file, "Guide.md");
        assert.equal(result.errors[0].line, 1);
        assert.equal(result.output, null);
    });

    test("reports a missing region", () => {
        const result = build(
            {
                ...basePages,
                "Guide.md": "<!-- include: Quickstart.cs#nope -->\n",
                "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
            },
            { "Quickstart.cs": example },
        );

        assert.match(messages(result)[0], /region 'nope'/);
    });

    test("reports an unclosed region", () => {
        const result = build(
            {
                ...basePages,
                "Guide.md": "<!-- include: X.cs#a -->\n",
                "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
            },
            { "X.cs": "// region wiki:a\nint a;\n" },
        );

        assert.ok(messages(result).some((m) => /not closed/.test(m)));
    });

    test("reports a duplicate region name in one file", () => {
        const result = build(
            {
                ...basePages,
                "Guide.md": "<!-- include: X.cs#a -->\n",
                "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
            },
            {
                "X.cs": "// region wiki:a\nint a;\n// endregion\n// region wiki:a\nint b;\n// endregion\n",
            },
        );

        assert.ok(messages(result).some((m) => /more than once/.test(m)));
    });

    test("reports a region without a name", () => {
        const result = build(
            {
                ...basePages,
                "Guide.md": "<!-- include: X.cs#a -->\n",
                "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
            },
            { "X.cs": "// region wiki:\nint a;\n// endregion\n" },
        );

        assert.ok(messages(result).some((m) => /without a name/.test(m)));
    });

    test("reports an endregion without a region", () => {
        const result = build(
            {
                ...basePages,
                "Guide.md": "<!-- include: X.cs#a -->\n",
                "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
            },
            { "X.cs": "int a;\n// endregion\n" },
        );

        assert.ok(
            messages(result).some((m) => /without an open region/.test(m)),
        );
    });

    test("reports nested regions", () => {
        const result = build(
            {
                ...basePages,
                "Guide.md": "<!-- include: X.cs#a -->\n",
                "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
            },
            {
                "X.cs": "// region wiki:a\n// region wiki:b\nint a;\n// endregion\n// endregion\n",
            },
        );

        assert.ok(messages(result).some((m) => /nested/i.test(m)));
    });

    test("reports a malformed include marker", () => {
        const result = build({
            ...basePages,
            "Guide.md": "<!-- include Quickstart.cs#quickstart -->\n",
            "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
        });

        assert.ok(
            messages(result).some((m) => /Malformed include marker/.test(m)),
        );
    });

    test("does not touch a code sample that only mentions include", () => {
        const result = build({
            ...basePages,
            "Guide.md":
                "Use the include marker like this: `<!-- include: A.cs#a -->` in a page.\n",
            "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
        });

        assert.deepEqual(result.errors, []);
    });

    test("normalizes line endings of the example file", () => {
        const result = build(
            {
                ...basePages,
                "Guide.md": "<!-- include: X.cs#a -->\n",
                "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
            },
            { "X.cs": "// region wiki:a\r\nint a;\r\n// endregion\r\n" },
        );

        assert.equal(result.output["Guide.md"], "int a;\n");
    });
});

describe("checks", () => {
    test("accepts a minimal valid wiki", () => {
        const result = build(basePages);

        assert.deepEqual(result.errors, []);
        assert.deepEqual(Object.keys(result.output).sort(), [
            "Home.md",
            "_Sidebar.md",
        ]);
    });

    test("requires Home.md and _Sidebar.md", () => {
        const result = build({ "Other.md": "text\n" });

        assert.ok(messages(result).some((m) => /Home\.md/.test(m)));
        assert.ok(messages(result).some((m) => /_Sidebar\.md/.test(m)));
    });

    test("reports a broken internal link", () => {
        const result = build({
            ...basePages,
            "Guide.md": "See [missing](Missing-Page).\n",
            "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
        });

        assert.ok(messages(result).some((m) => /Missing-Page/.test(m)));
    });

    test("accepts an internal link with an anchor", () => {
        const result = build({
            ...basePages,
            "Guide.md": "See [home](Home#top).\n",
            "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
        });

        assert.deepEqual(result.errors, []);
    });

    test("rejects an internal link with the .md extension", () => {
        const result = build({
            ...basePages,
            "Guide.md": "See [home](Home.md).\n",
            "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
        });

        assert.ok(messages(result).some((m) => /\.md extension/.test(m)));
    });

    test("ignores external links and anchors", () => {
        const result = build({
            ...basePages,
            "Guide.md":
                "[a](https://example.com) [b](mailto:x@example.com) [c](#section)\n",
            "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
        });

        assert.deepEqual(result.errors, []);
    });

    test("ignores links inside code blocks and inline code", () => {
        const result = build({
            ...basePages,
            "Guide.md": "```\n[x](Nope)\n```\n\nInline `[y](Nope)` text.\n",
            "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
        });

        assert.deepEqual(result.errors, []);
    });

    test("reports a missing image", () => {
        const result = build({
            ...basePages,
            "Guide.md": "![shot](images/nothing.png)\n",
            "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
        });

        assert.ok(messages(result).some((m) => /images\/nothing\.png/.test(m)));
    });

    test("accepts an existing image and copies images", () => {
        const result = build({
            ...basePages,
            "Guide.md": "![shot](images/a.png)\n",
            "_Sidebar.md": "[Home](Home) [Guide](Guide)\n",
            "images/a.png": "PNG",
            "images/.gitkeep": "",
        });

        assert.deepEqual(result.errors, []);
        assert.equal(result.output["images/a.png"], "PNG");
        assert.ok(!("images/.gitkeep" in result.output));
    });

    test("reports a page that is not in the sidebar", () => {
        const result = build({ ...basePages, "Guide.md": "text\n" });

        assert.ok(messages(result).some((m) => /Guide.*_Sidebar/.test(m)));
    });

    test("does not require Home, _Sidebar and _Footer in the sidebar", () => {
        const result = build({ ...basePages, "_Footer.md": "footer\n" });

        assert.deepEqual(result.errors, []);
    });

    test("excludes README.md from the output", () => {
        const result = build({ ...basePages, "README.md": "# Rules\n" });

        assert.deepEqual(result.errors, []);
        assert.ok(!("README.md" in result.output));
    });

    test("reports a page name with a space", () => {
        const result = build({ ...basePages, "My Page.md": "text\n" });

        assert.ok(result.errors.some((error) => error.file === "My Page.md"));
    });

    test("reports an unexpected top-level file", () => {
        const result = build({ ...basePages, "notes.txt": "text\n" });

        assert.ok(result.errors.some((error) => error.file === "notes.txt"));
    });

    test("accepts pages in a folder, links them by name and writes them to the folder", () => {
        const result = build({
            ...basePages,
            "_Sidebar.md": "- [Home](Home)\n- [Text](Text)\n",
            "Types/Text.md": "# Text\n\n[Home](Home)\n",
        });

        assert.deepEqual(result.errors, []);
        assert.ok("Types/Text.md" in result.output);
    });

    test("resolves includes in a page inside a folder", () => {
        const result = build(
            {
                ...basePages,
                "_Sidebar.md": "- [Home](Home)\n- [Text](Text)\n",
                "Types/Text.md": "```csharp\n<!-- include: A.cs#x -->\n```\n",
            },
            { "A.cs": "// region wiki:x\nvar a = 1;\n// endregion\n" },
        );

        assert.deepEqual(result.errors, []);
        assert.match(result.output["Types/Text.md"], /var a = 1;/);
    });

    test("reports a page in a folder that is not in the sidebar", () => {
        const result = build({ ...basePages, "Types/Text.md": "text\n" });

        assert.ok(
            messages(result).some((m) => /Types\/Text.*_Sidebar/.test(m)),
        );
    });

    test("reports a link to a missing page in a folder", () => {
        const result = build({
            ...basePages,
            "Home.md": "[x](Missing)\n",
        });

        assert.ok(messages(result).some((m) => /Missing/.test(m)));
    });

    test("reports a link that contains the folder", () => {
        const result = build({
            ...basePages,
            "_Sidebar.md": "- [Home](Home)\n- [Text](Text)\n",
            "Home.md": "[x](Types/Text)\n",
            "Types/Text.md": "text\n",
        });

        assert.ok(
            messages(result).some((m) =>
                /Types\/Text.*must not contain a folder.*'Text'/.test(m),
            ),
        );
    });

    test("reports a page name that is used in two folders", () => {
        const result = build({
            ...basePages,
            "_Sidebar.md": "- [Home](Home)\n- [Text](Text)\n",
            "A/Text.md": "text\n",
            "B/Text.md": "text\n",
        });

        assert.ok(messages(result).some((m) => /already used by/.test(m)));
    });

    test("reports a folder nested deeper than one level", () => {
        const result = build({ ...basePages, "A/B/Page.md": "text\n" });

        assert.ok(result.errors.some((error) => error.file === "A/B"));
    });

    test("reports a special page inside a folder", () => {
        const result = build({ ...basePages, "A/Home.md": "text\n" });

        assert.ok(result.errors.some((error) => error.file === "A/Home.md"));
    });

    test("reports a folder name with a space", () => {
        const result = build({ ...basePages, "My Folder/Page.md": "text\n" });

        assert.ok(result.errors.some((error) => error.file === "My Folder"));
    });

    test("reports an unexpected file in a folder", () => {
        const result = build({ ...basePages, "A/notes.txt": "text\n" });

        assert.ok(result.errors.some((error) => error.file === "A/notes.txt"));
    });

    test("ignores top-level dotfiles", () => {
        const result = build({ ...basePages, ".gitkeep": "" });

        assert.deepEqual(result.errors, []);
    });

    test("normalizes CRLF to LF", () => {
        const result = build({
            "Home.md": "# Home\r\n\r\ntext\r\n",
            "_Sidebar.md": "[Home](Home)\r\n",
        });

        assert.equal(result.output["Home.md"], "# Home\n\ntext\n");
        assert.equal(result.output["_Sidebar.md"], "[Home](Home)\n");
    });

    test("is deterministic", () => {
        const first = build(basePages);
        const second = build(basePages);

        assert.deepEqual(first.output, second.output);
    });

    test("does not write the output when there are errors", () => {
        const result = build({ ...basePages, "Guide.md": "[x](Missing)\n" });

        assert.ok(result.errors.length > 0);
        assert.equal(result.output, null);
    });
});

describe("formatErrors", () => {
    test("formats file, line and message", () => {
        const text = formatErrors([
            { file: "Guide.md", line: 3, message: "Broken." },
        ]);

        assert.equal(text, "Guide.md:3 Broken.");
    });

    test("omits the line when there is none", () => {
        const text = formatErrors([{ file: "Home.md", message: "Missing." }]);

        assert.equal(text, "Home.md Missing.");
    });
});

describe("syncToWiki", () => {
    function git(cwd, ...args) {
        return execFileSync("git", ["-c", "core.autocrlf=false", ...args], {
            cwd,
            encoding: "utf8",
        });
    }

    // Creates a bare "wiki" repository with one commit and a clone of it.
    function makeWiki() {
        const root = makeDir();
        const bare = path.join(root, "wiki.git");
        const clone = path.join(root, "clone");
        git(root, "init", "--bare", "-b", "master", bare);
        git(root, "clone", bare, clone);
        writeTree(clone, { "Old.md": "old\n", "Home.md": "old home\n" });
        git(clone, "add", "-A");
        git(
            clone,
            "-c",
            "user.name=t",
            "-c",
            "user.email=t@example.com",
            "commit",
            "-m",
            "initial",
        );
        git(clone, "push", "origin", "HEAD:master");
        return { bare, clone };
    }

    const author = {
        name: "github-actions[bot]",
        email: "41898282+github-actions[bot]@users.noreply.github.com",
    };

    test("commits and pushes changes and removes deleted pages", () => {
        const { bare, clone } = makeWiki();
        const built = makeDir();
        writeTree(built, { "Home.md": "new home\n", "New.md": "new\n" });

        const result = syncToWiki({
            builtDir: built,
            wikiDir: clone,
            message: "Sync wiki from abc",
            author,
        });

        assert.equal(result.changed, true);
        const check = path.join(makeDir(), "check");
        git(path.dirname(check), "clone", bare, check);
        assert.ok(!fs.existsSync(path.join(check, "Old.md")));
        assert.equal(
            fs.readFileSync(path.join(check, "Home.md"), "utf8"),
            "new home\n",
        );
        assert.equal(
            fs.readFileSync(path.join(check, "New.md"), "utf8"),
            "new\n",
        );
        assert.match(
            git(check, "log", "-1", "--format=%s%n%an"),
            /Sync wiki from abc\ngithub-actions\[bot\]/,
        );
    });

    test("does not commit when nothing changed", () => {
        const { bare, clone } = makeWiki();
        const built = makeDir();
        writeTree(built, { "Old.md": "old\n", "Home.md": "old home\n" });

        const result = syncToWiki({
            builtDir: built,
            wikiDir: clone,
            message: "Sync",
            author,
        });

        assert.equal(result.changed, false);
        const count = git(clone, "rev-list", "--count", "HEAD").trim();
        assert.equal(count, "1");
    });

    test("keeps the .git directory and copies nested folders", () => {
        const { clone } = makeWiki();
        const built = makeDir();
        writeTree(built, { "Home.md": "home\n", "images/a.png": "PNG" });

        syncToWiki({
            builtDir: built,
            wikiDir: clone,
            message: "Sync",
            author,
        });

        assert.ok(fs.existsSync(path.join(clone, ".git")));
        assert.equal(
            fs.readFileSync(path.join(clone, "images", "a.png"), "utf8"),
            "PNG",
        );
    });
});
