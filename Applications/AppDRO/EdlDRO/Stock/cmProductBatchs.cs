using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Stock
{
    public class enProductsID
    {
        public int ProductID { get; set; }
    }
    public class enProductBatchs
    {
        public int ProductID { get; set; }
        public int BatchID { get; set; }
        public string Batch { get; set; }
        public string ExpDate { get; set; }
        public DateTime VtoDate { get; set; }
    }
}
