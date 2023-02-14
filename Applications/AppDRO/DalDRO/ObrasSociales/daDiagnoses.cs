using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalDRO.ObrasSociales
{
    public class daDiagnoses : Bdl256.bdINPC
    {
        public daDiagnoses()
        {
            spGetList = "[med].[uspGetDiagnoses]";
            spGetData = "[med].[uspGetCrudDiagnoses]";
            spAddData = "[med].[uspAddCrudDiagnoses]";
            spUpdData = "[med].[uspUpdCrudDiagnoses]";
            spDelData = "[med].[uspDelCrudDiagnoses]";
        }
    }
}
