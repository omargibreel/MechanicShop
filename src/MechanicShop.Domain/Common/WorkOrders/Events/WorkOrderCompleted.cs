using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Domain.Common.WorkOrders.Events
{
    public sealed class WorkOrderCompleted : DomainEvent
    {
        public Guid WorkOrderId { get; set; }
    }
}
