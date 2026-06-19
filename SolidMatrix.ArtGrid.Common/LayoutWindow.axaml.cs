using Avalonia.Controls;

namespace SolidMatrix.ArtGrid.Common;

public sealed partial class LayoutWindow : Window
{
    public LayoutViewModel ViewModel { get; }

    public LayoutWindow() : this(new LayoutViewModel())
    {
    }

    public LayoutWindow(LayoutViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = ViewModel;
        InitializeComponent();
    }

    public void NavigateTo(Control view)
    {
        ContentHost.Content = view;
    }
}