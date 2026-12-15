using System.Collections.Generic;
using System.IO;
using System.Text;

namespace katalog;

public static class CatalogFile
{
    public const string FilePath = "dane/pozycje.txt";

    public static List<CatalogItem> LoadAll()
    {
        var items = new List<CatalogItem>();
        foreach (var line in File.ReadAllLines(FilePath, Encoding.UTF8))
        {
            var item = ParseLine(line);
            if (item != null)
            {
                items.Add(item);
            }
        }
        return items;
    }

    private static CatalogItem? ParseLine(string line)
    {
        var parts = line.Split(';');
        if (parts.Length != 3)
        {
            return null;
        }
        if (!int.TryParse(parts[1], out var year) || !int.TryParse(parts[2], out var rating))
        {
            return null;
        }
        return new CatalogItem(parts[0].Trim(), year, rating);
    }
}
