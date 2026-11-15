using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Domain.Common.WorkOrders.Enums
{
    public enum WorkOrderState
    {
        Scheduled,
        InProgress,
        Completed,
        Cancelled
    }
}
