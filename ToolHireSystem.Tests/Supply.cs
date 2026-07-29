using System;
using System.Data;

namespace ToolHireSystem
{
    public class Supply
    {
        private readonly int supplyId;
        private readonly string type;
        private readonly string description;
        private readonly decimal price;
        private readonly string status;

        public Supply()
        {
            supplyId = 0;
            type = "";
            description = "";
            price = 0;
            status = "";
        }

        public Supply(int supplyId, string type, string description, decimal price, string status)
        {
            this.supplyId = supplyId;
            this.type = type;
            this.description = description;
            this.price = price;
            this.status = status;
        }

        public static int GetNextSupplyId()
        {
            return 1;
        }

        public void AddSupply()
        {
            // Stub method for testing
        }

        public static DataSet GetSuppliesByType(DataSet DS, string type)
        {
            return DS;
        }

        public void UpdateSupply()
        {
            // Stub method for testing
        }

        public static void RemoveSupply(int supplyId)
        {
            // Stub method for testing
        }

        public static decimal GetPrice(int supplyId)
        {
            return 0;
        }
    }
}
