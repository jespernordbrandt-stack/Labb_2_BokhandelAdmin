namespace BokhandelAdmin.UIModels;

public class BookInformationRow
{
    public string Isbn13 { get; set; } = "";
    public string Title { get; set; } = "";
    public string Authors { get; set; } = "";
    public string Category { get; set; } = "";
    public string Publisher { get; set; } = "";
    public string Language { get; set; } = "";

    public decimal Price { get; set; }
    public int? Pages { get; set; }
    public DateOnly? PublicationDate { get; set; }

    public string Stores { get; set; } = "";
    public List<int> StoreIds { get; set; } = new();
    public int TotalStock { get; set; }
}