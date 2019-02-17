using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP.Deudores
{
    public class daAdmDocTypes : Bdl256.bdRegs
    {
        public daAdmDocTypes()
        {
            spGetList = "";
            spGetData = "[sal].[uspGetRegsAdmDocTypes]";
            spUpdData = "[sal].[uspUpdRegsAdmDocTypes]";
        }
    }
}