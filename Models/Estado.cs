using System;
using System.Collections.Generic;

namespace CryptoApp.Models;

public partial class Estado
{
    public uint IdEstados { get; set; }

    public string? CountryCode { get; set; }

    public string? Estado1 { get; set; }

    public int IdErp { get; set; }

    public DateTime Lupdate { get; set; }
}
