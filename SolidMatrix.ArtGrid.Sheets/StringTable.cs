using System.Globalization;

namespace SolidMatrix.ArtGrid.Sheets;

internal static class StringTable
{
    private static readonly Dictionary<string, string> En = new()
    {
        ["Files"] = "Files",
        ["Prefix"] = "Prefix",
        ["Suffix"] = "Suffix",
        ["Clear"] = "Clear",
        ["Add"] = "Add",
        ["Save"] = "Save",
        ["AddImagesTitle"] = "Add Images",
        ["ImageFilesFilter"] = "Image Files",
        ["SavePdfTitle"] = "Save PDF",
        ["PdfFilter"] = "PDF",
        ["StatusReady"] = "Ready",
        ["StatusGenerating"] = "Generating",
        ["StatusGeneratingProgress"] = "Generating {0}/{1}",
        ["StatusSaved"] = "Saved",
        ["StatusError"] = "Error: {0}",
        ["AppTitle"] = "SolidMatrix ArtGrid Sheets",
    };

    private static readonly Dictionary<string, string> Zh = new()
    {
        ["Files"] = "文件",
        ["Prefix"] = "前缀",
        ["Suffix"] = "后缀",
        ["Clear"] = "清除",
        ["Add"] = "添加",
        ["Save"] = "保存",
        ["AddImagesTitle"] = "添加图片",
        ["ImageFilesFilter"] = "图片文件",
        ["SavePdfTitle"] = "保存 PDF",
        ["PdfFilter"] = "PDF",
        ["StatusReady"] = "就绪",
        ["StatusGenerating"] = "生成中",
        ["StatusGeneratingProgress"] = "生成中 {0}/{1}",
        ["StatusSaved"] = "已保存",
        ["StatusError"] = "错误: {0}",
        ["AppTitle"] = "SolidMatrix ArtGrid Sheets",
    };

    public static string Get(string key)
    {
        var culture = CultureInfo.CurrentUICulture;
        var table = culture.Name.StartsWith("zh", StringComparison.OrdinalIgnoreCase) ? Zh : En;
        return table.TryGetValue(key, out var value) ? value : key;
    }
}