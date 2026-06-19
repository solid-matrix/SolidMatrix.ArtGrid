using System.Globalization;

namespace SolidMatrix.ArtGrid.Models;

internal static class StringTable
{
    private static readonly Dictionary<string, string> En = new()
    {
        ["AppTitle"] = "SolidMatrix ArtGrid Models",
        ["StatusReady"] = "Ready",
        ["StatusGenerating"] = "Generating",
        ["StatusGeneratingProgress"] = "Generating {0}/{1}",
        ["StatusSaved"] = "Saved",
        ["StatusError"] = "Error: {0}",

        ["Layout"] = "Layout",
        ["RepeatMode"] = "Repeat",
        ["Rotation"] = "Rotation",
        ["ShowLabel"] = "Show Label",
        ["ModelArea"] = "Model Area",
        ["ColorArea"] = "Pattern Area",
        ["Scale"] = "Scale (%)",
        ["TransX"] = "Offset X",
        ["TransY"] = "Offset Y",
        ["Reset"] = "Reset",
        ["Save"] = "Save",

        ["SaveFileTitle"] = "Save Image",
        ["JpegFilter"] = "JPEG Image",
        ["AllFilesFilter"] = "All Files",
    };

    private static readonly Dictionary<string, string> Zh = new()
    {
        ["AppTitle"] = "SolidMatrix ArtGrid Models",
        ["StatusReady"] = "就绪",
        ["StatusGenerating"] = "生成中",
        ["StatusGeneratingProgress"] = "生成中 {0}/{1}",
        ["StatusSaved"] = "已保存",
        ["StatusError"] = "错误: {0}",

        ["Layout"] = "模板",
        ["RepeatMode"] = "拼接方式",
        ["Rotation"] = "旋转角度",
        ["ShowLabel"] = "显示编号",
        ["ModelArea"] = "模特区域",
        ["ColorArea"] = "花型区域",
        ["Scale"] = "缩放(%)",
        ["TransX"] = "横向位移",
        ["TransY"] = "纵向位移",
        ["Reset"] = "重置",
        ["Save"] = "保存",

        ["SaveFileTitle"] = "保存文件",
        ["JpegFilter"] = "JPEG文件",
        ["AllFilesFilter"] = "所有文件",
    };

    public static string Get(string key)
    {
        var culture = CultureInfo.CurrentUICulture;
        var table = culture.Name.StartsWith("zh", StringComparison.OrdinalIgnoreCase) ? Zh : En;
        return table.TryGetValue(key, out var value) ? value : key;
    }
}