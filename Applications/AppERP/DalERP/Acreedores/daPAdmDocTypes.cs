using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP.Acreedores
{
    public class daAdmDocTypes : Bdl256.bdRegs
    {
        public daAdmDocTypes()
        {
            spGetData = "[pur].[uspGetRegsAdmDocTypes]";
            spUpdData = "[pur].[uspUpdRegsAdmDocTypes]";
        }
    }
}