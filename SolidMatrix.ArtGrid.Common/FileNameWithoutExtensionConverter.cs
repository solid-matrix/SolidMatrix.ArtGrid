using Avalonia.Data.Converters;
using System.Globalization;

namespace SolidMatrix.ArtGrid.Common;

public sealed class FileNameWithoutExtensionConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is string path
            ? Path.GetFileNameWithoutExtension(path)
            : value;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
