using System;
using System.Collections.Generic;

namespace P2_kadaikaiketu1.Models;

public partial class KakeiboTable
{
    public int Id { get; set; }

    public int Amount { get; set; }

    public string? Date { get; set; }

    public string? Category { get; set; }

    public string? Memo { get; set; }
}
