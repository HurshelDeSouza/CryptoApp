using System;
using System.Collections.Generic;

namespace CryptoApp.Models;

public partial class CustomerBen
{
    public int IdCb { get; set; }

    public string IdCustomer { get; set; } = null!;

    public string? Nombre { get; set; }

    public string? ApePat { get; set; }

    public string? ApeMat { get; set; }

    public string? Tel { get; set; }

    public string? Relacion { get; set; }

    public decimal? Porce { get; set; }
}
