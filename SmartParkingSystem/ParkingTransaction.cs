using System;

namespace SmartParkingSystem
{
    public class ParkingTransaction
    {
        public string PlateNumber { get; set; }
        public string VehicleType { get; set; }
        public int HoursParked { get; set; }
        public string AssignedSlot { get; set; }

        private const decimal CarRate = 50.0m;
        private const decimal MotorcycleRate = 30.0m;
        private const decimal VanRate = 70.0m;
        private const decimal ServiceCharge = 20.0m;
        private const decimal OvertimeRatePerHour = 15.0m;

        public ParkingTransaction(string plateNumber, string vehicleType, int hoursParked, string assignedSlot)
        {
            PlateNumber = plateNumber;
            VehicleType = vehicleType;
            HoursParked = hoursParked;
            AssignedSlot = assignedSlot;
        }

        public decimal ComputeStandardFee()
        {
            decimal rate = 0;
            if (VehicleType == "Car") rate = CarRate;
            else if (VehicleType == "Motorcycle") rate = MotorcycleRate;
            else if (VehicleType == "Van") rate = VanRate;

            return rate * HoursParked;
        }

        public decimal ComputeOvertimeFee()
        {
            if (HoursParked > 8)
            {
                int overtimeHours = HoursParked - 8;
                return overtimeHours * OvertimeRatePerHour;
            }
            return 0;
        }

        public decimal GetServiceCharge()
        {
            return ServiceCharge;
        }

        public decimal ComputeSubtotal()
        {
            return ComputeStandardFee() + ComputeOvertimeFee() + GetServiceCharge();
        }

        public decimal ComputeTotalAfterDiscount(string discountType)
        {
            decimal subtotal = ComputeSubtotal();

            if (discountType == "Employee")
            {
                return subtotal - (subtotal * 0.10m);
            }
            else if (discountType == "Senior Citizen")
            {
                return subtotal - (subtotal * 0.20m); // Assuming 20% for Senior
            }
            return subtotal; // No discount
        }
    }
}