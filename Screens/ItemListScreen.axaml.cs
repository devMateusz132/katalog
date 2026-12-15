using System.Collections.Generic;
using System.IO;
using Avalonia.Controls;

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
}
