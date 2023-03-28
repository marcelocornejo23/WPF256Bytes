using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalDRO.Ventas
{
    public class daDocForms : Bdl256.bdENPC
    {
        public daDocForms()
        {
            spGetList = "[sal].[uspGetDocForms]";
        }

    }
}
