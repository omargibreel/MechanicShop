using MechanicShop.Domain.Common;
using MechanicShop.Domain.Common.Constants;
using MechanicShop.Domain.Common.Results;
using MechanicShop.Domain.Common.Results.Abstractions;
using MechanicShop.Domain.Customers;
using MechanicShop.Domain.Customers.Vehicles;
using MechanicShop.Domain.Employees;
using MechanicShop.Domain.Identity;
using MechanicShop.Domain.WorkOrders;
using MechanicShop.Domain.WorkOrders.Enums;
using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Security.Principal;
using System.Text;

namespace MechanicShop.Domain.WorkOrders
{
    public sealed class WorkOrder : AuditableEntity
    {

    }
}

//المرحلة 5: RepairTasks و Parts (نفس الفكرة + حسابات)
//RepairDurationInMinutes.cs
//PartErrors.cs ⬅️ Part.cs
//RepairTaskErrors.cs ⬅️ RepairTask.cs
//✅ اكتب Tests: PartTests و RepairTaskTests.
//المرحلة 6: Workorders(الأساسي — بيجمع Vehicle + Employee + RepairTask)
//Spot.cs و WorkOrderState.cs
//WorkOrderErrors.cs
//WorkOrder.cs (تقدر تسيب خاصية Invoice? Invoice لآخر خطوة أو تضيفها بعد Invoice).
//WorkOrderCollectionModified.cs و WorkOrderCompleted.cs
//✅ اكتب Tests: WorkOrderTests(خاصةً الـ State Machine و IsEditable).
//المرحلة 7: Workorders / Billing(الفواتير في الآخر)
//InvoiceStatus.cs
//InvoiceLineItemErrors.cs ⬅️ InvoiceLineItem.cs
//InvoiceErrors.cs ⬅️ Invoice.cs(وضيف public Invoice? Invoice { get; set; }
//في WorkOrder).
//✅ اكتب Tests: InvoiceLineItemTests و InvoiceTests (وهنا هتتعامل مع FakeTimeProvider).