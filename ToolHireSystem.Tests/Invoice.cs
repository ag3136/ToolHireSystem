using System;
using System.Data;

namespace ToolHireSystem
{
    public class Invoice
    {
        private readonly int transId;
        private readonly int custId;
        private readonly DateTime date;
        private readonly decimal balance;
        private readonly string status;

        public Invoice()
        {
            transId = 0;
            custId = 0;
            date = DateTime.Now;
            balance = 0;
            status = "";
        }

        public Invoice(int transId, int custId, DateTime date, decimal balance, string status)
        {
            this.transId = transId;
            this.custId = custId;
            this.date = date;
            this.balance = balance;
            this.status = status;
        }

        public static int GetNextTransId()
        {
            return 1;
        }

        public void AddInvoice()
        {
            // Stub method for testing
        }

        public static DataSet GetInvoiceByCustomerId(DataSet DS, int custId)
        {
            return DS;
        }

        public static void UpdateInvoiceStatus(int transId)
        {
            // Stub method for testing
        }
    }
}
