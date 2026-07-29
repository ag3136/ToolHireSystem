using System;
using System.Data;

namespace ToolHireSystem
{
    public class Rental
    {
        private readonly int rentalId;
        private readonly int transId;
        private readonly DateTime rentalDate;
        private readonly DateTime returnDate;
        private readonly string status;

        public Rental()
        {
            rentalId = 0;
            transId = 0;
            rentalDate = DateTime.Now;
            returnDate = DateTime.Now;
            status = "";
        }

        public Rental(int rentalId, int transId, DateTime rentalDate, DateTime returnDate, string status)
        {
            this.rentalId = rentalId;
            this.transId = transId;
            this.rentalDate = rentalDate;
            this.returnDate = returnDate;
            this.status = status;
        }

        public static int GetNextRentalId()
        {
            return 1;
        }

        public void AddRental()
        {
            // Stub method for testing
        }

        public static DataSet GetRentalsByTransId(DataSet DS, int transId)
        {
            return DS;
        }

        public static void UpdateRentalStatus(int rentalId, string status)
        {
            // Stub method for testing
        }
    }
}
