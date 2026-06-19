namespace SolidMatrix.ArtGrid.Sheets;

public static class Strings
{
    // XAML labels
    public static string Files => StringTable.Get("Files");
    public static string Prefix => StringTable.Get("Prefix");
    public static string Suffix => StringTable.Get("Suffix");
    public static string Clear => StringTable.Get("Clear");
    public static string Add => StringTable.Get("Add");
    public static string Save => StringTable.Get("Save");

    // File picker dialogs
    public static string AddImagesTitle => StringTable.Get("AddImagesTitle");
    public static string ImageFilesFilter => StringTable.Get("ImageFilesFilter");
    public static string SavePdfTitle => StringTable.Get("SavePdfTitle");
    public static string PdfFilter => StringTable.Get("PdfFilter");

    // Status text
    public static string StatusReady => StringTable.Get("StatusReady");
    public static string StatusGenerating => StringTable.Get("StatusGenerating");
    public static string StatusGeneratingProgress(int current, int total) =>
        string.Format(StringTable.Get("StatusGeneratingProgress"), current, total);
    public static string StatusSaved => StringTable.Get("StatusSaved");
    public static string StatusError(string message) =>
        string.Format(StringTable.Get("StatusError"), message);

    // Window title
    public static string AppTitle => StringTable.Get("AppTitle");
}