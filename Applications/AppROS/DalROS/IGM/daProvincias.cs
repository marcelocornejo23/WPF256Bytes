using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalROS.IGM
{
    public class daProvincias : Bdl256.bdINPC
    {
        public daProvincias()
        {
            spGetList = "[igm].[uspGetProvincias]";
        }
    }
}
