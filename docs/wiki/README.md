# Writing the wiki

This folder is the source of the project's
[GitHub wiki](https://github.com/Eydamos/streamerbot-extension-config-ui/wiki). A CI job copies it to the wiki on every
merge to `master`. This `README.md` is **not** copied, it is only for people who write pages.

## Rules

- **Language:** English.
- **Only change the pages here.** Never edit the wiki on GitHub. The sync mirrors this folder completely, so pages that
  exist only in the wiki are deleted by the next sync.
- **Keep the wiki in step with the code.** A pull request that changes the public API or the behavior described here
  updates the affected pages in the same pull request (see `AGENTS.md`).
- **Only describe what exists.** Do not add pages for planned features.
- **"Since X.Y.Z":** Features added after the first release carry a note such as "Since 1.2.0". Until that release is
  published, write "Since 1.2.0 (unreleased)". Features of the first release need no note.

## Pages and names

- Page names are the file names: `Getting-Started.md` becomes the page "Getting Started". Use letters, digits, `-` and
  `_` only, and hyphens instead of spaces.
- `Home.md` is the start page. `_Sidebar.md` is the sidebar. Every other page has to be linked in `_Sidebar.md`, so
  readers can find it. `_Footer.md` is optional.
- Link to another page without the `.md` extension: `[Getting Started](Getting-Started)`, with an optional anchor
  (`Getting-Started#installation`).
- **Folders:** A topic with many pages gets a folder next to its overview page: `Field-Types.md` is the overview and
  `Field-Types/Text.md` is a page below it. Folders may be nested one level deep only and hold only pages (and no
  `Home`, `_Sidebar` or `_Footer`). Name the folder like the overview page. The folder only orders the sources: GitHub
  serves `Field-Types/Text.md` as the page "Text" (`/wiki/Text`) and reads a link with the folder (`Field-Types/Text`)
  as the page "Field-Types" in the version "Text". So link a page in a folder by its bare name, also from other pages:
  `[Text](Text)`. Because of that, page names have to be unique over all folders and the top level. Pages in folders
  have to be linked in `_Sidebar.md` too.

## Images

Screenshots go to `images/`, in a folder with the path of their page: the images of `Field-Types/Bool.md` are in
`images/Field-Types/Bool/`, the images of `Config-Window.md` are in `images/Config-Window/`. The file names are fixed
and descriptive (`plain.png`, `all-options.png`). Link them from the wiki root, also from a page in a folder:
`![Alt text](images/Field-Types/Bool/plain.png)`. GitHub shows every page at the top level of the wiki, so this path
works for every page. The preview of the repository cannot show the images of pages in folders. Update the images in the
same pull request when the UI changes. Most images come from the sandbox (see `CONTRIBUTING.md`).

## Code examples

Examples that show library code come from compiled, tested code in the `ExtensionConfigUi.Examples` project, so they
cannot silently go out of date. In the example code, mark the part to show:

```csharp
// region wiki:quickstart
var definition = ConfigBuilder.Create("anna", "demo").Build();
// endregion
```

In the page, put the marker on its own line inside a code block:

````markdown
```csharp
<!-- include: Quickstart.cs#quickstart -->
```
````

The path is relative to the `ExtensionConfigUi.Examples` folder, the region name may contain lowercase letters, digits
and `-`. The sync replaces the marker with the code between the markers, without the marker lines and without the common
indentation. Regions must not be nested, a name may be used once per file, and every region needs `// endregion`.

## Checking your changes

Run the checker before you push. It builds the wiki into a temporary folder and reports problems (missing example file
or region, broken links and images, pages missing in the sidebar, bad file names):

```
node scripts/wiki/check.mjs
```

The tests of the checker run with `node --test scripts/wiki`. The same checks run for every pull request that touches
the wiki, the examples or the scripts.
