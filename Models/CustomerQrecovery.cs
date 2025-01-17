using System;
using System.Collections.Generic;

namespace CryptoApp.Models;

public partial class CustomerQrecovery
{
    public int IdCustomerQrecovery { get; set; }

    public string Question { get; set; } = null!;

    public virtual ICollection<CustomerQuestion> CustomerQuestions { get; set; } = new List<CustomerQuestion>();
}
