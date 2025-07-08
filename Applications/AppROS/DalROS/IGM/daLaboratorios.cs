using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalROS.IGM
{
    public class daLaboratorios : Bdl256.bdINPC
    {
        public daLaboratorios()
        {
            spGetList = "[igm].[uspGetLaboratorios]";
        }
    }
}
