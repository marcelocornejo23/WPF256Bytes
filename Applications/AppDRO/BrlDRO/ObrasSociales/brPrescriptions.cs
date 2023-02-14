using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlDRO.ObrasSociales
{
    public class brDocsPrescriptions : Brl256.brDocs
    {
        public brDocsPrescriptions()
        {
            _oDal = new DalDRO.ObrasSociales.daPrescriptions();
        }
    }
}
