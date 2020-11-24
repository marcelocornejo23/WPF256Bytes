using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalDRO
{
    public class daAdmDocTypes : Bdl256.bdRegs
    {
        public daAdmDocTypes()
        {
            spGetData = "[snt].[uspGetRegsAdmDocTypes]";
            spUpdData = "[snt].[uspUpdRegsAdmDocTypes]";
        }
    }
}