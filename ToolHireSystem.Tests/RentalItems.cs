using System;
using System.Data;

namespace ToolHireSystem
{
    public class RentalItems
    {
        private readonly int rentalItemId;
        private readonly int rentalId;
        private readonly int supplyId;
        private readonly int quantity;
        private readonly decimal price;

        public RentalItems()
        {
            rentalItemId = 0;
            rentalId = 0;
            supplyId = 0;
            quantity = 0;
            price = 0;
        }

        public RentalItems(int rentalItemId, int rentalId, int supplyId, int quantity, decimal price)
        {
            this.rentalItemId = rentalItemId;
            this.rentalId = rentalId;
            this.supplyId = supplyId;
            this.quantity = quantity;
            this.price = price;
        }

        public static int GetNextRentalItemId()
        {
            return 1;
        }

        public void AddRentalItem()
        {
            // Stub method for testing
        }

        public static DataSet GetRentalItemsByRentalId(DataSet DS, int rentalId)
        {
            return DS;
        }

        public static decimal CalculateTotalPrice(int rentalId)
        {
            return 0;
        }
    }
}
