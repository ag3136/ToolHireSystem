using System;
using System.Data;

namespace ToolHireSystem
{
    public class Payment
    {
        private readonly int paymentId;
        private readonly int transId;
        private readonly DateTime paymentDate;
        private readonly decimal amount;
        private readonly string paymentMethod;

        public Payment()
        {
            paymentId = 0;
            transId = 0;
            paymentDate = DateTime.Now;
            amount = 0;
            paymentMethod = "";
        }

        public Payment(int paymentId, int transId, DateTime paymentDate, decimal amount, string paymentMethod)
        {
            this.paymentId = paymentId;
            this.transId = transId;
            this.paymentDate = paymentDate;
            this.amount = amount;
            this.paymentMethod = paymentMethod;
        }

        public static int GetNextPaymentId()
        {
            return 1;
        }

        public void AddPayment()
        {
            // Stub method for testing
        }

        public static DataSet GetPaymentsByTransId(DataSet DS, int transId)
        {
            return DS;
        }
    }
}
