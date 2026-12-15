using System.Collections.Generic;
using System.IO;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace katalog.Screens;

public partial class ItemListScreen : UserControl
{
    private List<CatalogItem> _items = new();

    public ItemListScreen()
    {
        InitializeComponent();
        LoadItems();
    }

    private void LoadItems()
    {
        try
        {
            _items = CatalogFile.LoadAll();
        }
        catch (IOException)
        {
            StatusText.Text = $"Nie udało się wczytać pliku {CatalogFile.FilePath}.";
            return;
        }
        ShowItems();
    }

    private void ShowItems()
    {
        ItemsList.Items.Clear();
        foreach (var item in _items)
        {
            ItemsList.Items.Add(item.ToString());
        }
        StatusText.Text = $"Wczytano pozycji: {_items.Count}";
    }

    private void ItemsList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        DetailsButton.IsEnabled = ItemsList.SelectedIndex >= 0;
    }

    private void DetailsButton_Click(object? sender, RoutedEventArgs e)
    {
        ShowSelectedItemDetails();
    }

    private void AddButton_Click(object? sender, RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is MainWindow window)
        {
            window.ShowScreen(new AddItemScreen());
        }
    }

    private void OnCountClick(object? sender, RoutedEventArgs e)
    {
        var lines = File.ReadAllLines("dane/pozycje.txt");
        CountText.Text = $"Pozycji w pliku: {lines.Length}";
    }

    private void ItemsList_DoubleTapped(object? sender, TappedEventArgs e)
    {
        ShowSelectedItemDetails();
    }

    private void ShowSelectedItemDetails()
    {
        var index = ItemsList.SelectedIndex;
        if (index < 0 || index >= _items.Count)
        {
            return;
        }
        if (TopLevel.GetTopLevel(this) is MainWindow window)
        {
            window.ShowScreen(new ItemDetailsScreen(_items[index]));
        }
    }
}
