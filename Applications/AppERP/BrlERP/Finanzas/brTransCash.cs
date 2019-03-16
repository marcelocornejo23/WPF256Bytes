using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Finanzas
{
    public class brDocsTransCash : BrlERP.Finanzas.brFincBase
    {
        public brDocsTransCash()
        {
            _oDal = new DalERP.Finanzas.daTransCash();
        }
    }
}