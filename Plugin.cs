using ClassIsland.Core.Abstractions;
using ClassIsland.Core.Attributes;
using ClassIsland.Core.Extensions.Registry;
using ClassIslandWordRotation.Views.Components;
using ClassIslandWordRotation.Views.SettingsPages;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ClassIslandWordRotation;

/// <summary>
/// 高考英语 3500 词轮播插件入口。
/// </summary>
[PluginEntrance]
public class Plugin : PluginBase
{
    public override void Initialize(HostBuilderContext context, IServiceCollection services)
    {
        // 注册主界面组件及其设置界面
        services.AddComponent<WordRotationComponent, WordRotationSettingsControl>();

        // 注册插件设置页
        services.AddSettingsPage<WordRotationSettingsPage>();
    }
}
