using System;
using System.Collections.Generic;

namespace DateMonthCalculationApplication.Entity;

public partial class CalculationResult
{
    public int Id { get; set; }

    public int? Operation { get; set; }

    public string? InputData { get; set; }

    public string? OutputData { get; set; }
}
