using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalWPF
{
    public class daParameters : Bdl256.bdParameters
    {
        public daParameters()
        {
            spGetParameters = "[dbo].[uspGetParameters]";
        }
    }
}
