using System;
using System.Collections.Generic;

namespace CryptoApp.Models;

public partial class CustomerQuestion
{
    public int IdCustomerQuestions { get; set; }

    public int IdCustomer { get; set; }

    public int IdQuestion { get; set; }

    public string Response { get; set; } = null!;

    public int Order { get; set; }

    public virtual Customer IdCustomerNavigation { get; set; } = null!;

    public virtual CustomerQrecovery IdQuestionNavigation { get; set; } = null!;
}
