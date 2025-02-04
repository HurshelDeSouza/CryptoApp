using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CryptoApp.Models;

public partial class CustomerPic
{
    public int IdcustomerPic { get; set; }

    public int IdCustomer { get; set; }

    [Required]
    public string Type { get; set; }

    public string? PictureName { get; set; }

    public byte[]? PictureFront { get; set; }

    public byte[]? PictureBack { get; set; }
}
