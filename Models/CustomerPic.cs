using System;
using System.Collections.Generic;

namespace CryptoApp.Models;

public partial class CustomerPic
{
    public int IdcustomerPic { get; set; }

    public int IdCustomer { get; set; }

    public string? Type { get; set; }

    public string? PictureName { get; set; }

    public byte[]? Picture { get; set; }
}
