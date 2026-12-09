using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Threading;
using ClassIsland.Core.Abstractions.Controls;
using ClassIsland.Core.Attributes;
using ClassIslandWordRotation.Models;
using ClassIslandWordRotation.Services;

namespace ClassIslandWordRotation.Views.Components;

/// <summary>
/// 高考英语 3500 词轮播组件。
/// </summary>
[ComponentInfo(
    "8F3D2C41-5A67-4E90-B1C8-6D2A7E4F9B03",
    "英语单词轮播",
    "",
    "每隔固定时间轮换显示一个高考英语大纲词条，含中文释义。")]
public partial class WordRotationComponent : ComponentBase<WordRotationSettings>, INotifyPropertyChanged
{
    private readonly WordListService _wordListService = new();

    private DispatcherTimer? _timer;
    private WordRotationSettings? _boundSettings;

    private string? _currentWord;
    private string? _currentDefinition;
    private string? _currentIndex;

    public WordRotationComponent()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 当前显示的英文单词。
    /// </summary>
    public string? CurrentWord
    {
        get => _currentWord;
        private set => SetField(ref _currentWord, value);
    }

    /// <summary>
    /// 当前显示的中文释义。
    /// </summary>
    public string? CurrentDefinition
    {
        get => _currentDefinition;
        private set => SetField(ref _currentDefinition, value);
    }

    /// <summary>
    /// 进度指示，如 "12 / 3824"。
    /// </summary>
    public string? CurrentIndex
    {
        get => _currentIndex;
        private set => SetField(ref _currentIndex, value);
    }

    /// <summary>
    /// 是否显示中文释义。
    /// </summary>
    public bool ShowDefinition => Settings?.ShowDefinition ?? true;

    private void Visual_OnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        var settings = Settings;
        if (settings is null)
        {
            return;
        }

        // 订阅设置变更，使设置界面中的改动立即生效
        _boundSettings = settings;
        settings.PropertyChanged += OnSettingsPropertyChanged;

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(GetIntervalSeconds(settings))
        };
        _timer.Tick += OnTimerTick;
        _timer.Start();

        ShowNextWord();
    }

    private void Visual_OnDetachedFromVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (_boundSettings is not null)
        {
            _boundSettings.PropertyChanged -= OnSettingsPropertyChanged;
            _boundSettings = null;
        }

        if (_timer is not null)
        {
            _timer.Tick -= OnTimerTick;
            _timer.Stop();
            _timer = null;
        }
    }

    private void OnSettingsPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        var settings = _boundSettings;
        if (settings is null)
        {
            return;
        }

        switch (e.PropertyName)
        {
            case nameof(WordRotationSettings.IntervalSeconds):
                if (_timer is not null)
                {
                    _timer.Interval = TimeSpan.FromSeconds(GetIntervalSeconds(settings));
                }

                break;

            case nameof(WordRotationSettings.ShowDefinition):
                OnPropertyChanged(nameof(ShowDefinition));
                break;

            case nameof(WordRotationSettings.IncludePhrases):
            case nameof(WordRotationSettings.Shuffle):
                // 词表范围或取词方式变化后重新取词
                ShowNextWord();
                break;
        }
    }

    /// <summary>
    /// 获取有效的轮换间隔，限制在 5 秒 ~ 1 小时，避免误填导致卡死。
    /// </summary>
    private static int GetIntervalSeconds(WordRotationSettings settings)
    {
        return Math.Clamp(settings.IntervalSeconds, 5, 3600);
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        ShowNextWord();
    }

    private void ShowNextWord()
    {
        var settings = _boundSettings;
        if (settings is null)
        {
            return;
        }

        var entries = _wordListService.GetEntries(settings.IncludePhrases);
        var cursor = settings.Cursor;
        var entry = _wordListService.GetNext(
            settings.IncludePhrases,
            settings.Shuffle,
            ref cursor,
            CurrentWord);

        // 顺序模式下游标需要写回设置以便断点续播
        if (!settings.Shuffle)
        {
            settings.Cursor = cursor;
        }

        CurrentWord = entry.Word;
        CurrentDefinition = entry.Definition;

        var position = settings.Shuffle
            ? entries.Count
            : (cursor % Math.Max(entries.Count, 1)) + 1;
        CurrentIndex = $"{position} / {entries.Count}";
    }

    public new event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
