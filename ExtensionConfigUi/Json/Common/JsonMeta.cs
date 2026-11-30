using ExtensionConfigUi.Text;
using Newtonsoft.Json.Linq;

namespace ExtensionConfigUi.Json.Common;

/// <summary>The metadata keys of a stored JSON (values or schema): <c>$format</c>, <c>$version</c> and <c>$author</c>.</summary>
internal sealed class JsonMeta
{
    public const string FormatKey = "$format";
    public const string VersionKey = "$version";
    public const string AuthorKey = "$author";

    private JsonMeta(SemanticVersion format, SemanticVersion? version, string? author)
    {
        Format = format;
        Version = version;
        Author = author;
    }

    /// <summary>The data format version. Any major version, the caller compares it with <see cref="FormatVersion"/>.</summary>
    public SemanticVersion Format { get; }

    /// <summary>The version of the description that wrote the values, or <c>null</c> if it is missing or not a semantic version.</summary>
    public SemanticVersion? Version { get; }

    /// <summary>The owner (<c>anna.subathon</c>), or <c>null</c> if there is none.</summary>
    public string? Author { get; }

    /// <summary>
    /// Recognizes stored values of this library without a description: a JSON object with a valid <c>$format</c> and an
    /// <c>$author</c>. Used to tell our data from foreign data.
    /// </summary>
    public static bool TryParse(string? text, out JsonMeta? meta)
    {
        meta = null;
        if (!JsonParsing.TryParseObject(text, out JObject obj, out _) || !TryRead(obj, out JsonMeta? read))
        {
            return false;
        }

        if (string.IsNullOrEmpty(read!.Author))
        {
            return false;
        }

        meta = read;
        return true;
    }

    /// <summary>Reads the metadata of a parsed object. Only a valid <c>$format</c> is required.</summary>
    public static bool TryRead(JObject obj, out JsonMeta? meta)
    {
        FormatStatus status = FormatVersion.Check(obj, out SemanticVersion format);
        meta = status is FormatStatus.Missing or FormatStatus.Invalid ? null : Read(obj, format);
        return meta is not null;
    }

    /// <summary>Reads the metadata of an object whose <c>$format</c> is already checked and parsed.</summary>
    public static JsonMeta Read(JObject obj, SemanticVersion format)
    {
        SemanticVersion? version = null;
        if (
            obj[VersionKey] is { Type: JTokenType.String } versionToken
            && SemanticVersion.TryParse((string?)versionToken, out SemanticVersion parsed)
        )
        {
            version = parsed;
        }

        string? author = obj[AuthorKey] is { Type: JTokenType.String } authorToken ? (string?)authorToken : null;
        return new JsonMeta(format, version, author);
    }
}
