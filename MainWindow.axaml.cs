using Avalonia.Controls;
using katalog.Screens;

namespace katalog;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ShowScreen(new ItemListScreen());
    }

    public void ShowScreen(Control screen)
    {
        ScreenHost.Content = screen;
    }
}
