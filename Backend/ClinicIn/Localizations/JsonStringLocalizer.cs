using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Localization;

namespace ClinicIn.Localizations;

// Reads Resources/{ar,en,fr}.json, chosen by the request's Accept-Language.
public class JsonStringLocalizer : IStringLocalizer
{
    private readonly ConcurrentDictionary<string, Dictionary<string, string>> _cultures = new();
    private readonly string _folder;

    public JsonStringLocalizer(IHostEnvironment environment) => _folder = Path.Combine(environment.ContentRootPath, "Resources");

    public LocalizedString this[string name]
        => Strings.TryGetValue(name, out var value) ? new(name, value) : new(name, name, resourceNotFound: true);

    public LocalizedString this[string name, params object[] arguments]
        => new(name, string.Format(this[name].Value, arguments));

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
        => Strings.Select(p => new LocalizedString(p.Key, p.Value));

    private Dictionary<string, string> Strings => _cultures.GetOrAdd(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName, culture =>
    {
        var path = Path.Combine(_folder, $"{culture}.json");
        return File.Exists(path)
            ? JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path))!
            : new();
    });
}
