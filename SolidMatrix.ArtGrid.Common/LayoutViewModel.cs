using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SolidMatrix.ArtGrid.Common;

public partial class LayoutViewModel : ObservableObject
{
    [ObservableProperty] internal partial bool ProgressIsIndeterminate { get; set; } = false;

    [ObservableProperty] internal partial double ProgressValue { get; set; }

    [ObservableProperty] internal partial string StatusText { get; set; } = string.Empty;

    [ObservableProperty] internal partial bool IsBusy { get; set; }

    public void SetStatusText(string text)
    {
        if (Dispatcher.UIThread.CheckAccess())
            StatusText = text;
        else
            Dispatcher.UIThread.Post(() => StatusText = text);
    }

    public void SetBusy(bool busy)
    {
        if (Dispatcher.UIThread.CheckAccess())
            IsBusy = busy;
        else
            Dispatcher.UIThread.Post(() => IsBusy = busy);
    }

    public void SetProgressValue(double value)
    {
        if (Dispatcher.UIThread.CheckAccess())
        {
            ProgressIsIndeterminate = false;
            ProgressValue = value;
        }
        else
            Dispatcher.UIThread.Post(() =>
            {
                ProgressIsIndeterminate = false;
                ProgressValue = value;
            });
    }

    public void SetProgressIndeterminate(bool indeterminate)
    {
        if (Dispatcher.UIThread.CheckAccess())
            ProgressIsIndeterminate = indeterminate;
        else
            Dispatcher.UIThread.Post(() => ProgressIsIndeterminate = indeterminate);
    }
}