using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Domain.WorkOrders.Billing
{
    public enum InvoiceStatus
    {
        Unpaid = 0,
        Paid = 1,
        Refunded = 2
    }
}
