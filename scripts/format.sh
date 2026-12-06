#!/usr/bin/env bash
# Formats the repository, or only checks formatting with --check (used by the Git hook and CI).
#
#   scripts/format.sh                        fix formatting in place
#   scripts/format.sh --check                report problems and exit with a non-zero code, change nothing
#   scripts/format.sh --check --since <ref>  the same, but only for the files changed since <ref> (used by the pull
#                                            request check in CI). A change to the formatter settings, the tools or
#                                            this script checks all files.
#   scripts/format.sh --check --staged       the same, but only for the staged files (used by the pre-commit hook)
#
# Covers: C#, XML-based files (csproj, props, slnx, xaml, ...), JSON, YAML, Markdown and other text files.
# Requires the .NET SDK (10 or newer) and Node.js, see the README.
set -euo pipefail

cd "$(git rev-parse --show-toplevel)"

check=false
since=""
staged=false
while [[ $# -gt 0 ]]; do
    case "$1" in
        --check) check=true ;;
        --staged)
            staged=true
            since="the staged files"
            ;;
        --since)
            since="${2:?--since needs a git ref}"
            shift
            ;;
        *)
            echo "Unknown argument: $1" >&2
            exit 1
            ;;
    esac
    shift
done

# The files to look at. Empty means all files.
changed=()
if [[ -n "$since" ]]; then
    while IFS= read -r -d '' file; do
        changed+=("$file")
    done < <(
        if $staged; then
            git diff --cached --name-only -z --diff-filter=ACMR
        else
            git diff --name-only -z --diff-filter=ACMR "$since"...HEAD
        fi
    )

    # Settings of the formatters decide how every file is formatted, so a change to them checks everything.
    for file in "${changed[@]}"; do
        case "$file" in
            .editorconfig | .prettierrc.json | .prettierignore | .csharpierignore | global.json | package.json |                 package-lock.json | Directory.Build.props | .config/dotnet-tools.json | scripts/format.sh)
                echo "$file changed, checking all files."
                changed=()
                since=""
                break
                ;;
        esac
    done

    if [[ -n "$since" && ${#changed[@]} -eq 0 ]]; then
        echo "No changed files, nothing to check."
        exit 0
    fi
    if [[ -n "$since" ]]; then
        if $staged; then
            echo "Checking ${#changed[@]} staged files."
        else
            echo "Checking ${#changed[@]} files changed since $since."
        fi
    fi
fi

# Reads lines from stdin into the array with the given name (mapfile needs bash 4, macOS ships bash 3).
read_lines() {
    local name="$1" line
    eval "$name=()"
    while IFS= read -r line; do
        eval "$name+=(\"\$line\")"
    done
}

# Prints the changed files with one of the given extensions, one per line.
changed_with_extension() {
    local file extension wanted
    for file in "${changed[@]}"; do
        extension="${file##*.}"
        for wanted in "$@"; do
            if [[ "$extension" == "$wanted" ]]; then
                echo "$file"
                break
            fi
        done
    done
}

failed=false
dotnet tool restore >/dev/null

# 1. C# and XML-based files: CSharpier
echo "==> CSharpier"
if [[ -n "$since" ]]; then
    read_lines files < <(changed_with_extension cs csproj props targets slnx xaml xml)
    if [[ ${#files[@]} -gt 0 ]]; then
        if $check; then
            dotnet csharpier check "${files[@]}" || failed=true
        else
            dotnet csharpier format "${files[@]}"
        fi
    fi
elif $check; then
    dotnet csharpier check . || failed=true
else
    dotnet csharpier format .
fi

# 2. C# code style rules from .editorconfig (naming, var, namespaces, usings, ...)
echo "==> dotnet format (code style)"
include=()
if [[ -n "$since" ]]; then
    read_lines files < <(changed_with_extension cs)
    include=(--include "${files[@]}")
fi
if [[ -n "$since" && ${#include[@]} -eq 1 ]]; then
    echo "No changed C# files."
elif $check; then
    dotnet format style ExtensionConfigUi.slnx --verify-no-changes --severity error "${include[@]}" || failed=true
else
    dotnet format style ExtensionConfigUi.slnx --severity error "${include[@]}"
fi

# 3. Markdown (wrapped at 120 columns), JSON and YAML: Prettier
echo "==> Prettier"
if ! command -v npm >/dev/null 2>&1; then
    echo "Node.js (npm) is required to format Markdown, JSON and YAML. See the README." >&2
    exit 1
fi
if [[ ! -d node_modules/prettier ]]; then
    npm ci --no-audit --no-fund >/dev/null
fi
targets=(.)
if [[ -n "$since" ]]; then
    # Only the files that Prettier formats. With all changed files (images too), the command line becomes too long
    # for npx on Windows.
    read_lines targets < <(changed_with_extension md json yml yaml js mjs)
fi
if [[ -n "$since" && ${#targets[@]} -eq 0 ]]; then
    echo "No changed Markdown, JSON, YAML or JavaScript files."
elif $check; then
    npx --no-install prettier --check --ignore-unknown "${targets[@]}" || failed=true
else
    npx --no-install prettier --write --ignore-unknown "${targets[@]}" >/dev/null
fi

# 4. Whitespace rules from .editorconfig for all text files:
#    line endings, BOM, trailing whitespace, final newline
echo "==> EditorConfig whitespace rules"
while IFS= read -r -d '' file; do
    case "$file" in
        *.cs | *.csproj | *.props | *.targets | *.slnx | *.xaml | *.xml | *.config | *.resx | \
            *.json | *.yml | *.yaml | *.md | *.sh | \
            .editorconfig | .gitignore | .gitattributes) ;;
        *) continue ;;
    esac
    if $check; then
        dotnet tool run editorconfig-fix "$file" --any --all --verify >/dev/null || {
            echo "Not formatted: $file"
            failed=true
        }
    else
        dotnet tool run editorconfig-fix "$file" --any --all >/dev/null
    fi
done < <(
    if [[ -n "$since" ]]; then
        printf '%s\0' "${changed[@]}"
    else
        git ls-files -z --cached --others --exclude-standard
    fi
)

if $failed; then
    echo
    echo "Formatting problems found. Run 'scripts/format.sh' to fix them." >&2
    exit 1
fi
echo "Formatting OK."
