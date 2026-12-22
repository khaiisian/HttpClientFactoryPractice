namespace HttpClientFactoryPractice.Api.Models;

public class ItemModel
{
    public int? Id { get; set; }
    public string? ItemName { get; set; }

    public decimal? ItemPrice { get; set; }
}

public class CreateItemModel
{
    public string? ItemName { get; set; }

    public decimal? ItemPrice { get; set; }
}

public class UpdateItem
{
    public string? ItemName { get; set; }

    public decimal? ItemPrice { get; set; }
}