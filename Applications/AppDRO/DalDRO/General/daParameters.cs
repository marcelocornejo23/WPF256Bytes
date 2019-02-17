using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalDRO
{
    public class daParameters : Bdl256.bdParameters
    {
        public daParameters()
        {
            spGetParameters = "[gen].[uspGetParameters]";
        }
    }
}
