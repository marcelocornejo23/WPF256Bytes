using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Finanzas
{
    public class brDocsTransBank : BrlERP.Finanzas.brFincBase
    {
        public brDocsTransBank()
        {
            _oDal = new DalERP.Finanzas.daTransBank();
        }
    }
}