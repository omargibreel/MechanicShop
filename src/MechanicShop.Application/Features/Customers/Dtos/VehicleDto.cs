using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Customers.Dtos
{
    public sealed record VehicleDto(string Make, string Model, string Year, string LicensePlate);
}
