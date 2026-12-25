namespace GN50_C_Basic02_C_Basic02;

/// <summary>Shared type for the whole assignment: a book with a title and a page count.</summary>
public class Book
{
    public string Title { get; set; }
    public int Pages { get; set; }

    public Book(string title, int pages)
    {
        Title = title;
        Pages = pages;
    }

    public override string ToString() => $"{Title} ({Pages} pages)";
}
