using System;
using System.Collections.Generic;

namespace HttpClientFactoryPractice.Db.AppDbContextModels;

public partial class TblItem
{
    public int ItemId { get; set; }

    public string? ItemName { get; set; }

    public decimal? ItemPrice { get; set; }

    public bool DeleteFlag { get; set; }
}
