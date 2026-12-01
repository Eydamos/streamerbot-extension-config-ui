using System.Collections.Generic;
using ExtensionConfigUi.Api.Exceptions;
using ExtensionConfigUi.Internal;
using ExtensionConfigUi.Snapshot;
using ExtensionConfigUi.Storage.Host;
using Streamer.bot.Plugin.Interface;

namespace ExtensionConfigUi.Api;

/// <summary>
/// Reads the stored values of a config in any action, without the description. The reader loads the values and the
/// schema once when it is created and keeps them as a snapshot. Create a new reader for each run of an action.
/// </summary>
/// <remarks>
/// A field is empty if it is optional without a default, if a required field has no value yet, or if it sits in a group
/// whose switch is off. <see cref="Get{T}(string)"/> throws for an empty field, the other forms do not. Every form
/// throws a <see cref="ConfigKeyException"/> for an unknown key and a <see cref="ConfigTypeException"/> for a type that
/// does not fit the field, also if the field is empty.
/// </remarks>
public sealed class ConfigReader
{
    private readonly SnapshotValues _values;

    /// <summary>Reads the config <paramref name="name"/> and logs the warnings about it once.</summary>
    /// <param name="cph">The <c>CPH</c> object of the action.</param>
    /// <param name="name">The name of the config, as in <see cref="ConfigBuilder.Create"/>.</param>
    /// <param name="author">
    /// The author name of the extension, as in <see cref="ConfigBuilder.Create"/>. With it the reader warns if a variable
    /// of the config belongs to someone else.
    /// </param>
    /// <exception cref="ConfigDefinitionException">The name or the author breaks the naming rules.</exception>
    /// <exception cref="ConfigNotFoundException">The config is not set up, run the setup action.</exception>
    /// <exception cref="ConfigUnreadableException">The host failed, or the stored data cannot be used.</exception>
    public ConfigReader(IInlineInvokeProxy cph, string name, string? author = null)
        : this(new CphVariableStore(cph), name, author) { }

    internal ConfigReader(IVariableStore store, string name, string? author)
    {
        var snapshot = ConfigSnapshot.Load(Guard.NotNull(store, nameof(store)), name, author);
        _values = snapshot.Values;
        Warnings = snapshot.Warnings;
    }

    /// <summary>What is wrong with the stored config but does not stop the reader. The reader logged them too.</summary>
    public IReadOnlyList<ConfigWarning> Warnings { get; }

    /// <summary>Reads a field.</summary>
    /// <typeparam name="T">
    /// <c>int</c> and every other number type for an integer or decimal field (only without loss), <c>bool</c>,
    /// <c>string</c> for text and choice, <c>string[]</c> for multiple choice, <c>TimeSpan</c> for time and duration,
    /// <c>DateTime</c> for date and date and time.
    /// </typeparam>
    /// <exception cref="ConfigEmptyValueException">The field is empty.</exception>
    /// <exception cref="ConfigKeyException">The key is no field.</exception>
    /// <exception cref="ConfigTypeException">The field cannot be read as <typeparamref name="T"/>.</exception>
    public T Get<T>(string key) =>
        _values.TryRead(key, out T value) ? value : throw new ConfigEmptyValueException(ReaderMessages.EmptyValue(key));

    /// <summary>Reads a field, or returns <paramref name="fallback"/> if the field is empty.</summary>
    /// <exception cref="ConfigKeyException">The key is no field.</exception>
    /// <exception cref="ConfigTypeException">The field cannot be read as <typeparamref name="T"/>.</exception>
    public T Get<T>(string key, T fallback) => _values.TryRead(key, out T value) ? value : fallback;

    /// <summary>Reads a field. Returns <c>false</c> and the default of <typeparamref name="T"/> if the field is empty.</summary>
    /// <exception cref="ConfigKeyException">The key is no field.</exception>
    /// <exception cref="ConfigTypeException">The field cannot be read as <typeparamref name="T"/>.</exception>
    public bool TryGet<T>(string key, out T value) => _values.TryRead(key, out value);

    /// <summary>Reads a field of a value type, or returns <c>null</c> if the field is empty.</summary>
    /// <exception cref="ConfigKeyException">The key is no field.</exception>
    /// <exception cref="ConfigTypeException">The field cannot be read as <typeparamref name="T"/>.</exception>
    public T? GetOrNull<T>(string key)
        where T : struct => _values.TryRead(key, out T value) ? value : null;

    /// <summary>Reads a text or choice field, or returns <c>null</c> if the field is empty.</summary>
    /// <exception cref="ConfigKeyException">The key is no field.</exception>
    /// <exception cref="ConfigTypeException">The field is no text and no choice field.</exception>
    public string? GetStringOrNull(string key) => _values.TryRead(key, out string value) ? value : null;
}
