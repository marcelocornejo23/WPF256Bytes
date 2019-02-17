using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Deudores
{
    public class cmDocPayments : EdlERP.Finanzas.cmDocFincBInv
    {
        public cmDocPayments()
        {
            Entity = new EdlERP.cmCustomer();
        }
    }
}
