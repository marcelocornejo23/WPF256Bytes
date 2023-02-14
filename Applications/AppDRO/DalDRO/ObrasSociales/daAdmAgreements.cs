using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalDRO.ObrasSociales
{
    public class daAdmAgreements : Bdl256.bdINPC
    {
        public daAdmAgreements()
        {
            spGetList = "[med].[uspGetAdmAgreements]";
            spGetData = "[med].[uspGetCrudAdmAgreements]";
            spAddData = "[med].[uspAddCrudAdmAgreements]";
            spUpdData = "[med].[uspUpdCrudAdmAgreements]";
            spDelData = "[med].[uspDelCrudAdmAgreements]";
        }
    }
}
