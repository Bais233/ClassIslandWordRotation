using System.Text.Json.Serialization;

namespace ClassIslandWordRotation.Models;

/// <summary>
/// 一个词条：英文单词 + 中文释义。
/// </summary>
public class WordEntry
{
    /// <summary>
    /// 英文词条，单词或短语。
    /// </summary>
    [JsonPropertyName("w")]
    public string Word { get; set; } = string.Empty;

    /// <summary>
    /// 中文释义，含词性标记，如 "n. 能力;才能"。
    /// </summary>
    [JsonPropertyName("d")]
    public string Definition { get; set; } = string.Empty;

    /// <summary>
    /// 1 表示短语，0 表示单词。
    /// </summary>
    [JsonPropertyName("p")]
    public int IsPhrase { get; set; }
}
