using System.Text.Json;
using ClassIslandWordRotation.Models;

namespace ClassIslandWordRotation.Services;

/// <summary>
/// 词表服务：加载内置的高考英语大纲词表并按设置取词。
/// </summary>
public class WordListService
{
    private const string ResourceName = "ClassIslandWordRotation.Assets.words.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly Lazy<Dictionary<string, string>> ShortDefinitions = new(() =>
    {
        using var stream = typeof(WordListService).Assembly.GetManifestResourceStream(
            "ClassIslandWordRotation.Assets.shortDefinitions.json");
        return stream is null ? new() : JsonSerializer.Deserialize<Dictionary<string, string>>(stream) ?? new();
    });

    private readonly Random _random = new();

    private List<WordEntry>? _allEntries;
    private List<WordEntry>? _filteredEntries;
    private bool _filteredIncludePhrases;

    /// <summary>
    /// 全部词条（单词 + 短语）。
    /// </summary>
    public IReadOnlyList<WordEntry> AllEntries => _allEntries ??= LoadEntries();

    /// <summary>
    /// 按设置筛选后的词条。
    /// </summary>
    public IReadOnlyList<WordEntry> GetEntries(bool includePhrases)
    {
        if (_filteredEntries is null || _filteredIncludePhrases != includePhrases)
        {
            _filteredIncludePhrases = includePhrases;
            _filteredEntries = includePhrases
                ? AllEntries.ToList()
                : AllEntries.Where(e => e.IsPhrase == 0).ToList();
        }

        return _filteredEntries;
    }

    /// <summary>
    /// 取下一个词条。
    /// </summary>
    /// <param name="includePhrases">是否包含短语</param>
    /// <param name="shuffle">是否随机取词</param>
    /// <param name="cursor">顺序模式下的游标，取词后自动前进</param>
    /// <param name="lastWord">上一个显示的单词，随机模式下用于避免连续重复</param>
    public WordEntry GetNext(bool includePhrases, bool shuffle, ref int cursor, string? lastWord)
    {
        var entries = GetEntries(includePhrases);
        if (entries.Count == 0)
        {
            return new WordEntry { Word = "（词表为空）", Definition = "" };
        }

        if (shuffle)
        {
            // 随机模式下尽量避免与上一个词重复
            for (var attempt = 0; attempt < 16; attempt++)
            {
                var candidate = entries[_random.Next(entries.Count)];
                if (!string.Equals(candidate.Word, lastWord, StringComparison.OrdinalIgnoreCase))
                {
                    return candidate;
                }
            }

            // 词表过小或全部重复时，退回直接随机
            return entries[_random.Next(entries.Count)];
        }

        // 顺序模式：游标循环
        if (cursor < 0 || cursor >= entries.Count)
        {
            cursor = 0;
        }

        var entry = entries[cursor];
        cursor = (cursor + 1) % entries.Count;
        return entry;
    }

    public static string GetDefinition(WordEntry entry, bool useShortDefinition)
    {
        if (useShortDefinition && ShortDefinitions.Value.TryGetValue(entry.Word, out var shortDefinition))
        {
            return shortDefinition;
        }

        const string placeholder = "na. ";
        return entry.Definition.StartsWith(placeholder, StringComparison.Ordinal)
            ? entry.Definition[placeholder.Length..]
            : entry.Definition;
    }

    private static List<WordEntry> LoadEntries()
    {
        var entries = new List<WordEntry>();

        try
        {
            var assembly = typeof(WordListService).Assembly;
            using var stream = assembly.GetManifestResourceStream(ResourceName);
            if (stream is not null)
            {
                using var reader = new StreamReader(stream);
                var loaded = JsonSerializer.Deserialize<List<WordEntry>>(reader.ReadToEnd(), JsonOptions);
                if (loaded is not null)
                {
                    entries.AddRange(loaded);
                }
            }
        }
        catch (Exception)
        {
            // 嵌入资源读取失败时退回文件系统加载
        }

        if (entries.Count == 0)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Assets", "words.json");
            if (File.Exists(path))
            {
                try
                {
                    var loaded = JsonSerializer.Deserialize<List<WordEntry>>(File.ReadAllText(path), JsonOptions);
                    if (loaded is not null)
                    {
                        entries.AddRange(loaded);
                    }
                }
                catch (Exception)
                {
                    // 忽略解析错误，返回空表
                }
            }
        }

        return entries;
    }
}
