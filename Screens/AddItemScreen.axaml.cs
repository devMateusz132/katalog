using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog.Screens;

public partial class AddItemScreen : UserControl
{
    private const int MinYear = 1000;
    private const int MinRating = 1;
    private const int MaxRating = 10;

    public AddItemScreen()
    {
        InitializeComponent();
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        var item = ReadItem();
        if (item != null && TrySave(item))
        {
            ShowItemList();
        }
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        ShowItemList();
    }

    private CatalogItem? ReadItem()
    {
        if (!TryReadTitle(out var title) || !TryReadYear(out var year) || !TryReadRating(out var rating))
        {
            return null;
        }
        return new CatalogItem(title, year, rating);
    }

    private bool TryReadTitle(out string title)
    {
        title = (TitleBox.Text ?? "").Trim();
        if (title.Length > 0 && !title.Contains(';'))
        {
            return true;
        }
        ShowError("Podaj tytuł. Tytuł nie może zawierać znaku „;”.");
        return false;
    }

    private bool TryReadYear(out int year)
    {
        var maxYear = DateTime.Today.Year;
        if (int.TryParse(YearBox.Text?.Trim(), out year) && year >= MinYear && year <= maxYear)
        {
            return true;
        }
        ShowError($"Rok musi być liczbą od {MinYear} do {maxYear}.");
        return false;
    }

    private bool TryReadRating(out int rating)
    {
        if (int.TryParse(RatingBox.Text?.Trim(), out rating) && rating >= MinRating && rating <= MaxRating)
        {
            return true;
        }
        ShowError($"Ocena musi być liczbą od {MinRating} do {MaxRating}.");
        return false;
    }

    private bool TrySave(CatalogItem item)
    {
        try
        {
            CatalogFile.Append(item);
            return true;
        }
        catch (IOException)
        {
            ShowError($"Nie udało się zapisać pliku {CatalogFile.FilePath}.");
            return false;
        }
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
    }

    private void ShowItemList()
    {
        if (TopLevel.GetTopLevel(this) is MainWindow window)
        {
            window.ShowScreen(new ItemListScreen());
        }
    }
}
