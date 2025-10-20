namespace Repository.Models;

public class Currency
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Rate { get; set; }
}
