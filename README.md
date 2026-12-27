# 高考英语 3500 词轮播

[![ClassIsland](https://img.shields.io/badge/ClassIsland-2.x-blue)](https://classisland.tech)

ClassIsland 2.x 插件。在主界面轮换显示高考英语大纲词条，含中文释义。

## 功能

- 每隔固定时间（默认 30 秒）轮换一个词条
- 词库内置 **3824 个单词 + 1069 个短语**，全部带中文释义
- 支持随机取词 / 按顺序播放
- 支持单独开关短语显示与中文释义
- 默认显示 1～2 个常用义，如 `on fire` 显示为“着火；兴奋”。在组件设置中关闭「精简释义」即可查看当前词条的完整释义
- 单词与释义字号可调
- 每个组件实例独立配置

## 安装

下载 [Releases](https://github.com/Bais233/ClassIslandWordRotation/releases) 中的 `.cipx` 文件，
放入 ClassIsland 的插件目录，或在应用内插件市场安装。

## 使用

1. 进入主界面编辑模式
2. 从组件库拖入「英语单词轮播」组件
3. 点击组件打开设置，调整轮换间隔、是否随机、字号等参数

## 开发

```bash
dotnet publish -c Release
```

产物位于 `cipx/ClassIslandWordRotation.cipx`。

> 打包流程的最后一步需要 **PowerShell 7（pwsh）** 生成 MD5 校验文件。
> 若未安装 PowerShell 7，可使用 `dotnet publish -c Release -p:GenerateHashSummary=false` 跳过。

### 环境要求

- .NET 8 SDK（`ClassIsland.PluginSdk 2.1.0.1` 的目标框架为 `net8.0`）
- 面向 **ClassIsland 2.1.0.1** 开发

## 数据来源

词表整理自公开的高考英语大纲词汇表，原始 CSV 数据来自
[busiyiworld/maimemo-export](https://github.com/busiyiworld/maimemo-export)
的 `PASS巧记3500词.csv`，经清洗去重后得到 4893 条词条（3824 个单词 + 1069 个短语）。

## 许可证

本插件代码以 [MIT](LICENSE) 许可发布。
使用的 `ClassIsland.PluginSdk` 以 LGPL-3.0-only 许可分发。
