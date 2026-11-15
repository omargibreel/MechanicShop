using MechanicShop.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Domain.Common.WorkOrders
{
    public static class WorkOrderErrors
    {
        public static Error WorkOrderIdRequired => Error.Validation(code:"WordOrderErrors.WorkOrderIdRequired", description: "Work order id is required.");
    }
}
