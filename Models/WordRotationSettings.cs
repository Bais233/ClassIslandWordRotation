using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ClassIslandWordRotation.Models;

/// <summary>
/// 组件设置。每个放置在主界面上的组件实例拥有各自独立的设置。
/// </summary>
/// <remarks>
/// 设置对象由 ClassIsland 负责序列化保存，因此所有属性必须为可序列化的简单类型。
/// </remarks>
public class WordRotationSettings : INotifyPropertyChanged
{
    private int _intervalSeconds = 30;
    private bool _includePhrases = true;
    private bool _shuffle = true;
    private bool _showDefinition = true;
    private bool _useShortDefinition = true;
    private int _cursor;
    private double _wordFontSize = 48;
    private double _definitionFontSize = 20;
    private int _definitionMaxLines = 2;

    /// <summary>
    /// 轮换间隔（秒）。
    /// </summary>
    public int IntervalSeconds
    {
        get => _intervalSeconds;
        set => SetField(ref _intervalSeconds, value);
    }

    /// <summary>
    /// 是否包含短语（多词词条）。
    /// </summary>
    public bool IncludePhrases
    {
        get => _includePhrases;
        set => SetField(ref _includePhrases, value);
    }

    /// <summary>
    /// 是否随机取词。关闭时按词表顺序依次显示。
    /// </summary>
    public bool Shuffle
    {
        get => _shuffle;
        set => SetField(ref _shuffle, value);
    }

    /// <summary>
    /// 是否显示中文释义。
    /// </summary>
    public bool ShowDefinition
    {
        get => _showDefinition;
        set => SetField(ref _showDefinition, value);
    }

    /// <summary>
    /// 是否只显示一到两个常用义。
    /// </summary>
    public bool UseShortDefinition
    {
        get => _useShortDefinition;
        set => SetField(ref _useShortDefinition, value);
    }

    /// <summary>
    /// 词表游标，用于顺序模式下断点续播。
    /// </summary>
    public int Cursor
    {
        get => _cursor;
        set => SetField(ref _cursor, value);
    }

    /// <summary>
    /// 英文单词字号。
    /// </summary>
    public double WordFontSize
    {
        get => _wordFontSize;
        set => SetField(ref _wordFontSize, value);
    }

    /// <summary>
    /// 中文释义字号。
    /// </summary>
    public double DefinitionFontSize
    {
        get => _definitionFontSize;
        set => SetField(ref _definitionFontSize, value);
    }

    /// <summary>
    /// 中文释义最多显示的行数，超出部分以省略号截断。
    /// </summary>
    public int DefinitionMaxLines
    {
        get => _definitionMaxLines;
        set => SetField(ref _definitionMaxLines, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
