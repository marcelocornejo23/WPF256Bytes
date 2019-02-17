using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DalERP
{
    public class daParIngBrutos : Bdl256.bdRegs
    {
        public daParIngBrutos()
        {
            spGetData = "[acc].[uspGetRegsParIngBrutos]";
            spUpdData = "[acc].[uspUpdRegsParIngBrutos]";
        }
    }
}
