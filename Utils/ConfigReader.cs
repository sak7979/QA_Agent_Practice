using System.Text.Json;

namespace GTLeap.Utils;

public sealed class ConfigReader
{
    private readonly IReadOnlyDictionary<string, string> _values;

    public ConfigReader(string? environment = null)
    {
        var selectedEnvironment = environment
            ?? Environment.GetEnvironmentVariable("TEST_ENV")
            ?? "Development";

        var values = LoadJson($"appsettings.{selectedEnvironment}.json");
        foreach (var pair in LoadJson("appsettings.json"))
        {
            values.TryAdd(pair.Key, pair.Value);
        }

        foreach (var pair in Environment.GetEnvironmentVariables().Cast<System.Collections.DictionaryEntry>())
        {
            if (pair.Key is string key && pair.Value is string value && key.StartsWith("TEST_", StringComparison.OrdinalIgnoreCase))
            {
                values[NormalizeKey(key)] = value;
            }
        }

        _values = values;
    }

    public string BaseUrl => GetRequired("BaseUrl", "TEST_BASE_URL");
    public string Username => GetRequired("Username", "TEST_USERNAME");
    public string Password => GetRequired("Password", "TEST_PASSWORD");
    public string Browser => GetOptional("Browser", "Chromium");
    public bool Headless => bool.Parse(GetOptional("Headless", "true"));
    public float SlowMo => float.Parse(GetOptional("SlowMo", "0"));

    public string GetRequired(string key, string? environmentVariable = null)
    {
        if (environmentVariable is not null)
        {
            var environmentValue = Environment.GetEnvironmentVariable(environmentVariable);
            if (!string.IsNullOrWhiteSpace(environmentValue))
            {
                return environmentValue;
            }
        }

        if (_values.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new InvalidOperationException($"Required configuration '{key}' was not found.");
    }

    public string GetOptional(string key, string defaultValue)
    {
        var environmentVariable = $"TEST_{key.ToUpperInvariant()}";
        var environmentValue = Environment.GetEnvironmentVariable(environmentVariable);
        if (!string.IsNullOrWhiteSpace(environmentValue))
        {
            return environmentValue;
        }

        if (_values.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        return defaultValue;
    }

    private static Dictionary<string, string> LoadJson(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, fileName);
        if (!File.Exists(path))
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        using var stream = File.OpenRead(path);
        var parsed = JsonSerializer.Deserialize<Dictionary<string, string>>(stream)
            ?? new Dictionary<string, string>();

        return new Dictionary<string, string>(parsed, StringComparer.OrdinalIgnoreCase);
    }

    private static string NormalizeKey(string environmentVariable) =>
        environmentVariable["TEST_".Length..].Replace('_', '.');
}
