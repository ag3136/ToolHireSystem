using System;
using System.Data;

namespace ToolHireSystem
{
    public class Customer
    {
        private readonly int custId;
        private readonly string firstName;
        private readonly string lastName;
        private readonly string eMail;
        private readonly string phone;
        private readonly decimal balance;
        private readonly string status;

        public Customer()
        {
            custId = 0;
            firstName = "";
            lastName = "";
            eMail = "";
            phone = "";
            balance = 0;
            status = "";
        }

        public Customer(int custId, string firstName, string lastName, string eMail, string phone, decimal balance, string status)
        {
            this.custId = custId;
            this.firstName = firstName;
            this.lastName = lastName;
            this.eMail = eMail;
            this.phone = phone;
            this.balance = balance;
            this.status = "A";
        }

        public static decimal GetBalance(int id)
        {
            return 0;
        }

        public static int GetNextCustId()
        {
            return 1;
        }

        public void RegCustomer()
        {
            // Stub method for testing
        }

        public static DataSet GetCustomerByLastName(DataSet DS, string lastname)
        {
            return DS;
        }

        public void UpdateCustomer()
        {
            // Stub method for testing
        }

        public static void CloseCustomer(int id)
        {
            // Stub method for testing
        }

        public void UpdateCustomerBalance(decimal updatedBalance)
        {
            // Stub method for testing
        }
    }
}
