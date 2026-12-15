namespace katalog;

public record CatalogItem(string Title, int Year, int Rating)
{
    public string ToLine() => $"{Title};{Year};{Rating}";

    public override string ToString() => $"{Title} ({Year}) — ocena {Rating}/10";
}
