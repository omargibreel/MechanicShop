using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Domain.WorkOrders.Enums
{
    public enum WorkOrderState
    {
        Scheduled,
        InProgress,
        Completed,
        Cancelled
    }
}
