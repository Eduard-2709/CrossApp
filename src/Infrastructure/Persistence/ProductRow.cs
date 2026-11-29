namespace Infrastructure.Persistence;

public sealed class ProductRow
{
    public string Id { get; set; } = "";
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";
    public int Quantity { get; set; }

    // Навігаційна властивість для зв'язку 1:N
    public List<BatchRow> Batches { get; set; } = [];
}
