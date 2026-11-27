#!/usr/bin/env bash
# Formats the repository, or only checks formatting with --check (used by the Git hook and CI).
#
#   scripts/format.sh           fix formatting in place
#   scripts/format.sh --check   report problems and exit with a non-zero code, change nothing
#
# Covers: C#, XML-based files (csproj, props, slnx, xaml, ...), JSON, YAML, Markdown and other text files.
# Requires the .NET SDK (10 or newer) and Node.js, see the README.
set -euo pipefail

cd "$(git rev-parse --show-toplevel)"

check=false
if [[ "${1:-}" == "--check" ]]; then
    check=true
fi

failed=false
dotnet tool restore >/dev/null

# 1. C# and XML-based files: CSharpier
echo "==> CSharpier"
if $check; then
    dotnet csharpier check . || failed=true
else
    dotnet csharpier format .
fi

# 2. C# code style rules from .editorconfig (naming, var, namespaces, usings, ...)
echo "==> dotnet format (code style)"
if $check; then
    dotnet format style ExtensionConfigUi.slnx --verify-no-changes --severity error || failed=true
else
    dotnet format style ExtensionConfigUi.slnx --severity error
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
if $check; then
    npx --no-install prettier --check . || failed=true
else
    npx --no-install prettier --write . >/dev/null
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
done < <(git ls-files -z --cached --others --exclude-standard)

if $failed; then
    echo
    echo "Formatting problems found. Run 'scripts/format.sh' to fix them." >&2
    exit 1
fi
echo "Formatting OK."
