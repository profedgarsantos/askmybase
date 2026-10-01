using System.Text.Json;

namespace AskMyBase.Core;

/// <summary>Dicionario chave/valor serializado em JSON numa unica coluna do banco.</summary>
public sealed class JsonBag
{
    private readonly Dictionary<string, string> _values;

    public JsonBag(string? json = null)
    {
        _values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(json))
            return;

        try
        {
            var parsed = JsonSerializer.Deserialize<Dictionary<string, string>>(json!);
            if (parsed is null)
                return;

            foreach (var pair in parsed)
                _values[pair.Key] = pair.Value ?? string.Empty;
        }
        catch (JsonException)
        {
            // JSON invalido e tratado como bag vazio.
        }
    }

    public string? Get(string key)
        => _values.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value) ? value : null;

    public bool GetBool(string key, bool fallback = false)
        => bool.TryParse(Get(key), out var value) ? value : fallback;

    public int GetInt(string key, int fallback)
        => int.TryParse(Get(key), out var value) ? value : fallback;

    public JsonBag Set(string key, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            _values.Remove(key);
        else
            _values[key] = value!;

        return this;
    }

    public string ToJson() => JsonSerializer.Serialize(_values);

    public override string ToString() => ToJson();
}
