namespace SolidMatrix.ArtGrid.Models;

public static class Strings
{
    // Window title
    public static string AppTitle => StringTable.Get("AppTitle");

    // Status text
    public static string StatusReady => StringTable.Get("StatusReady");
    public static string StatusGenerating => StringTable.Get("StatusGenerating");
    public static string StatusGeneratingProgress(int current, int total) =>
        string.Format(StringTable.Get("StatusGeneratingProgress"), current, total);
    public static string StatusSaved => StringTable.Get("StatusSaved");
    public static string StatusError(string message) =>
        string.Format(StringTable.Get("StatusError"), message);

    // Control labels
    public static string Layout => StringTable.Get("Layout");
    public static string RepeatMode => StringTable.Get("RepeatMode");
    public static string Rotation => StringTable.Get("Rotation");
    public static string ShowLabel => StringTable.Get("ShowLabel");
    public static string ModelArea => StringTable.Get("ModelArea");
    public static string ColorArea => StringTable.Get("ColorArea");
    public static string Scale => StringTable.Get("Scale");
    public static string TransX => StringTable.Get("TransX");
    public static string TransY => StringTable.Get("TransY");
    public static string Reset => StringTable.Get("Reset");
    public static string Save => StringTable.Get("Save");

    // File dialogs
    public static string SaveFileTitle => StringTable.Get("SaveFileTitle");
    public static string JpegFilter => StringTable.Get("JpegFilter");
    public static string AllFilesFilter => StringTable.Get("AllFilesFilter");
}