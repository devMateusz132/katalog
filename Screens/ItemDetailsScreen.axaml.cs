using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog.Screens;

public partial class ItemDetailsScreen : UserControl
{
    public ItemDetailsScreen()
    {
        InitializeComponent();
    }

    public ItemDetailsScreen(CatalogItem item) : this()
    {
        ShowItem(item);
    }

    private void ShowItem(CatalogItem item)
    {
        TitleText.Text = item.Title;
        YearText.Text = item.Year.ToString();
        RatingText.Text = $"{item.Rating}/10";
    }

    private void BackButton_Click(object? sender, RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is MainWindow window)
        {
            window.ShowScreen(new ItemListScreen());
        }
    }
}
