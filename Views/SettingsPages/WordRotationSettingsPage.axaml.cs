using ClassIsland.Core.Abstractions.Controls;
using ClassIsland.Core.Attributes;
using ClassIsland.Core.Enums.SettingsWindow;

namespace ClassIslandWordRotation.Views.SettingsPages;

/// <summary>
/// 插件设置页面。
/// </summary>
[SettingsPageInfo(
    "classisland.wordrotation.settings",
    "英语单词轮播",
    SettingsPageCategory.External)]
public partial class WordRotationSettingsPage : SettingsPageBase
{
    public WordRotationSettingsPage()
    {
        InitializeComponent();
    }
}
