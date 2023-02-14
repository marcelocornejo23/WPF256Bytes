using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalDRO.ObrasSociales
{
    public class daInsurances : Bdl256.bdINPC
    {
        public daInsurances()
        {
            spGetList = "[med].[uspGetInsurances]";
            spGetData = "[med].[uspGetCrudInsurances]";
            spAddData = "[med].[uspAddCrudInsurances]";
            spUpdData = "[med].[uspUpdCrudInsurances]";
            spDelData = "[med].[uspDelCrudInsurances]";
        }
    }
}
