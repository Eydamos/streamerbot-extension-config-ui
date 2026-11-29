// Builds the wiki from docs/wiki: checks the pages and resolves example includes.
// Pure Node.js (standard library only). The functions take paths as arguments and never read the environment.
import { execFileSync } from "node:child_process";
import fs from "node:fs";
import path from "node:path";

const includePattern = /^\s*<!--\s*include:\s*(\S+?)#([a-z0-9-]+)\s*-->\s*$/;
const looseIncludePattern = /<!--\s*include\b/;
const regionStartPattern = /^\s*\/\/\s*region\s+wiki:([^\s]*)\s*$/;
const regionEndPattern = /^\s*\/\/\s*endregion\s*$/;
const pageFilePattern = /^[A-Za-z0-9_][A-Za-z0-9_-]*\.md$/;
const specialPages = new Set(["Home", "_Sidebar", "_Footer"]);

function normalize(text) {
    return text.replace(/\r\n?/g, "\n");
}

function toLines(text) {
    const lines = normalize(text).split("\n");
    if (lines[lines.length - 1] === "") {
        lines.pop();
    }
    return lines;
}

function toPosix(file) {
    return file.split(path.sep).join("/");
}

// Returns the minimal common indentation of all non-empty lines and removes it.
function dedent(lines) {
    let indent = Infinity;
    for (const line of lines) {
        if (line.trim() === "") {
            continue;
        }
        indent = Math.min(indent, line.length - line.trimStart().length);
    }
    if (!Number.isFinite(indent)) {
        return lines;
    }
    return lines.map((line) => (line.trim() === "" ? "" : line.slice(indent)));
}

// Parses an example file into { regions: Map(name -> lines) } and reports problems in the file itself.
function parseExample(examplesDir, relativePath, errors) {
    const file = path.join(examplesDir, relativePath);
    const lines = toLines(fs.readFileSync(file, "utf8"));
    const regions = new Map();
    let open = null;

    lines.forEach((line, index) => {
        const lineNumber = index + 1;
        const start = regionStartPattern.exec(line);
        if (start) {
            const name = start[1];
            if (open) {
                errors.push({
                    file: relativePath,
                    line: lineNumber,
                    message: "Nested regions are not supported.",
                });
                return;
            }
            if (name === "") {
                errors.push({
                    file: relativePath,
                    line: lineNumber,
                    message: "Region without a name.",
                });
                open = { name: null, lines: [] };
                return;
            }
            if (regions.has(name)) {
                errors.push({
                    file: relativePath,
                    line: lineNumber,
                    message: `Region '${name}' is defined more than once.`,
                });
            }
            open = { name, lines: [], line: lineNumber };
            return;
        }
        if (regionEndPattern.test(line)) {
            if (!open) {
                errors.push({
                    file: relativePath,
                    line: lineNumber,
                    message: "'// endregion' without an open region.",
                });
                return;
            }
            if (open.name !== null && !regions.has(open.name)) {
                regions.set(open.name, open.lines);
            }
            open = null;
            return;
        }
        if (open) {
            open.lines.push(line);
        }
    });

    if (open) {
        errors.push({
            file: relativePath,
            line: open.line,
            message: `Region '${open.name ?? ""}' is not closed with '// endregion'.`,
        });
    }
    return regions;
}

// Removes fenced code blocks and inline code so links in code samples are not checked.
function stripCode(lines) {
    const result = [];
    let fenced = false;
    for (const line of lines) {
        if (/^\s*(```|~~~)/.test(line)) {
            fenced = !fenced;
            result.push("");
            continue;
        }
        result.push(fenced ? "" : line.replace(/`[^`]*`/g, ""));
    }
    return result;
}

function collectLinks(lines) {
    const links = [];
    const stripped = stripCode(lines);
    stripped.forEach((line, index) => {
        for (const match of line.matchAll(/(!?)\[[^\]]*\]\(([^)\s]+)\)/g)) {
            links.push({
                image: match[1] === "!",
                target: match[2],
                line: index + 1,
            });
        }
    });
    return links;
}

function isExternal(target) {
    return /^[a-z][a-z0-9+.-]*:/i.test(target) || target.startsWith("//");
}

function listFiles(dir, prefix = "") {
    const result = [];
    for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
        const relative = prefix + entry.name;
        if (entry.isDirectory()) {
            result.push(
                ...listFiles(path.join(dir, entry.name), relative + "/"),
            );
        } else {
            result.push(relative);
        }
    }
    return result;
}

/**
 * Checks the wiki sources and builds the wiki into outDir.
 * Returns { errors, files }. The output directory is only written when there are no errors.
 */
export function buildWiki({ sourceDir, examplesDir, outDir }) {
    const errors = [];
    const pages = new Map(); // page name -> lines (includes resolved)
    const assets = [];
    const exampleCache = new Map();

    // Reads the pages of a folder. The top level and the folders directly below it may hold pages, a page in a folder
    // is named "Folder/Page" here, but linked as "Page". Only the top level may hold the special pages and the README.md of the writers.
    const readPages = (relativeDir, depth) => {
        const dir = path.join(
            sourceDir,
            ...relativeDir.split("/").filter(Boolean),
        );
        const prefix = relativeDir === "" ? "" : relativeDir + "/";
        for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
            const relative = prefix + entry.name;
            if (
                entry.name.startsWith(".") ||
                (depth === 0 && entry.name === "README.md")
            ) {
                continue;
            }
            if (entry.isDirectory()) {
                if (depth === 0 && entry.name === "images") {
                    for (const file of listFiles(
                        path.join(dir, entry.name),
                        "images/",
                    )) {
                        if (!path.posix.basename(file).startsWith(".")) {
                            assets.push(file);
                        }
                    }
                } else if (
                    depth === 0 &&
                    pageFilePattern.test(entry.name + ".md")
                ) {
                    readPages(relative, depth + 1);
                } else {
                    errors.push({
                        file: relative,
                        message:
                            depth === 0
                                ? "Unexpected folder name. Use letters, digits, '-' and '_' only."
                                : "Unexpected folder. Pages may be nested one folder deep only.",
                    });
                }
                continue;
            }
            if (!entry.name.endsWith(".md")) {
                errors.push({
                    file: relative,
                    message:
                        "Unexpected file. Only Markdown pages are allowed.",
                });
                continue;
            }
            if (!pageFilePattern.test(entry.name)) {
                errors.push({
                    file: relative,
                    message:
                        "Page file names may only contain letters, digits, '-' and '_' (use hyphens instead of spaces).",
                });
                continue;
            }
            if (depth > 0 && specialPages.has(entry.name.slice(0, -3))) {
                errors.push({
                    file: relative,
                    message:
                        "Special pages (Home, _Sidebar, _Footer) belong in the top-level folder.",
                });
                continue;
            }
            pages.set(
                relative.slice(0, -3),
                toLines(fs.readFileSync(path.join(dir, entry.name), "utf8")),
            );
        }
    };
    readPages("", 0);

    // GitHub serves a page in a folder under its bare file name ("Field-Types/Text.md" is "/wiki/Text"), a link with the
    // folder ("Field-Types/Text") is read as the page "Field-Types" in the version "Text". So pages are linked by their
    // bare name, which has to be unique over all folders.
    const pagesByLinkName = new Map(); // bare page name -> page name
    for (const name of pages.keys()) {
        const linkName = name.split("/").pop();
        if (pagesByLinkName.has(linkName)) {
            errors.push({
                file: `${name}.md`,
                message: `The page name '${linkName}' is already used by '${pagesByLinkName.get(linkName)}.md'. GitHub links pages by their bare name, so page names have to be unique over all folders.`,
            });
            continue;
        }
        pagesByLinkName.set(linkName, name);
    }

    for (const required of ["Home", "_Sidebar"]) {
        if (!pages.has(required)) {
            errors.push({
                file: `${required}.md`,
                message: `The page ${required}.md is required.`,
            });
        }
    }

    // Resolve includes.
    const resolved = new Map();
    for (const [name, lines] of pages) {
        const file = `${name}.md`;
        const output = [];
        lines.forEach((line, index) => {
            const lineNumber = index + 1;
            const include = includePattern.exec(line);
            if (!include) {
                if (looseIncludePattern.test(line) && /^\s*<!--/.test(line)) {
                    errors.push({
                        file,
                        line: lineNumber,
                        message:
                            "Malformed include marker. Use '<!-- include: <file>#<region> -->'.",
                    });
                }
                output.push(line);
                return;
            }
            const [, examplePath, regionName] = include;
            const exampleFile = path.join(examplesDir, examplePath);
            if (!fs.existsSync(exampleFile)) {
                errors.push({
                    file,
                    line: lineNumber,
                    message: `Example file '${examplePath}' does not exist.`,
                });
                return;
            }
            if (!exampleCache.has(examplePath)) {
                exampleCache.set(
                    examplePath,
                    parseExample(examplesDir, examplePath, errors),
                );
            }
            const region = exampleCache.get(examplePath).get(regionName);
            if (!region) {
                errors.push({
                    file,
                    line: lineNumber,
                    message: `Example file '${examplePath}' has no region '${regionName}'.`,
                });
                return;
            }
            output.push(...dedent(region));
        });
        resolved.set(name, output);
    }

    // Check links and images.
    const sidebarTargets = new Set();
    for (const [name, lines] of pages) {
        const file = `${name}.md`;
        for (const link of collectLinks(lines)) {
            if (isExternal(link.target) || link.target.startsWith("#")) {
                continue;
            }
            if (link.image) {
                const imagePath = link.target.split("#")[0];
                if (!assets.includes(imagePath)) {
                    errors.push({
                        file,
                        line: link.line,
                        message: `Image '${imagePath}' does not exist.`,
                    });
                }
                continue;
            }
            const pageName = link.target.split("#")[0];
            if (pageName.endsWith(".md")) {
                errors.push({
                    file,
                    line: link.line,
                    message: `Link to '${pageName}' must not use the .md extension. Use '${pageName.slice(0, -3)}'.`,
                });
                continue;
            }
            if (pageName.includes("/")) {
                const bareName = pageName.split("/").pop();
                errors.push({
                    file,
                    line: link.line,
                    message: `Link to '${pageName}' must not contain a folder. GitHub links pages by their bare name. Use '${bareName}'.`,
                });
                continue;
            }
            const target = pagesByLinkName.get(pageName);
            if (target === undefined) {
                errors.push({
                    file,
                    line: link.line,
                    message: `Link to page '${pageName}', which does not exist.`,
                });
                continue;
            }
            if (name === "_Sidebar") {
                sidebarTargets.add(target);
            }
        }
    }

    if (pages.has("_Sidebar")) {
        for (const name of pages.keys()) {
            if (!specialPages.has(name) && !sidebarTargets.has(name)) {
                errors.push({
                    file: `${name}.md`,
                    message: `The page '${name}' is not linked in _Sidebar.md.`,
                });
            }
        }
    }

    if (errors.length > 0) {
        return { errors, files: [] };
    }

    fs.rmSync(outDir, { recursive: true, force: true });
    fs.mkdirSync(outDir, { recursive: true });
    const files = [];
    for (const [name, lines] of resolved) {
        const target = path.join(outDir, ...`${name}.md`.split("/"));
        fs.mkdirSync(path.dirname(target), { recursive: true });
        fs.writeFileSync(target, lines.join("\n") + "\n");
        files.push(`${name}.md`);
    }
    for (const asset of assets) {
        const target = path.join(outDir, ...asset.split("/"));
        fs.mkdirSync(path.dirname(target), { recursive: true });
        fs.copyFileSync(path.join(sourceDir, ...asset.split("/")), target);
        files.push(asset);
    }
    return { errors, files: files.map(toPosix) };
}

export function formatErrors(errors) {
    return errors
        .map((error) =>
            error.line
                ? `${error.file}:${error.line} ${error.message}`
                : `${error.file} ${error.message}`,
        )
        .join("\n");
}

function git(cwd, args) {
    return execFileSync("git", ["-c", "core.autocrlf=false", ...args], {
        cwd,
        encoding: "utf8",
    });
}

/**
 * Mirrors builtDir into the checked-out wiki repository, then commits and pushes if something changed.
 * Everything in wikiDir except .git is replaced. Returns { changed }.
 */
export function syncToWiki({
    builtDir,
    wikiDir,
    message,
    author,
    push = true,
}) {
    for (const entry of fs.readdirSync(wikiDir)) {
        if (entry !== ".git") {
            fs.rmSync(path.join(wikiDir, entry), {
                recursive: true,
                force: true,
            });
        }
    }
    fs.cpSync(builtDir, wikiDir, { recursive: true });

    git(wikiDir, ["add", "-A"]);
    if (git(wikiDir, ["status", "--porcelain"]).trim() === "") {
        return { changed: false };
    }
    git(wikiDir, [
        "-c",
        `user.name=${author.name}`,
        "-c",
        `user.email=${author.email}`,
        "commit",
        "-m",
        message,
    ]);
    if (push) {
        git(wikiDir, ["push"]);
    }
    return { changed: true };
}
