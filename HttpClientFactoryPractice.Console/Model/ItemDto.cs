namespace HttpClientFactoryPractice.Console.Model;

public class ItemDto
{
    public int ItemId { get; set; }

    public string? ItemName { get; set; }

    public decimal? ItemPrice { get; set; }

    public bool DeleteFlag { get; set; }
}

public class CreateItemDto
{
    public string? ItemName { get; set; }

    public decimal? ItemPrice { get; set; }
}

public class UpdateItemDto
{
    public string? ItemName { get; set; }

    public decimal? ItemPrice { get; set; }
}