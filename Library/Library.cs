namespace Library;

public record Library
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public double  Price { get; set; }
    public int Stock { get; set; }
    
}