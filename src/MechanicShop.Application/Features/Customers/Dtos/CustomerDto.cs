using System;
using System.Collections.Generic;
using System.Text;

namespace MechanicShop.Application.Features.Customers.Dtos
{
    public class CustomerDto
    {
        public Guid CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<VehicleDto> Vehicles { get; set; } = [];

        public sealed record VehicleDto(string Make, string Model, string Year, string LicensePlate);
    }
}
