using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wsAlfaBeta
{
    public class HelperBD
    {

        public static string GetBDConnectionString()
        {
            string constring = "Server=VSROSFAR06; Database=SGCRosfar; Persist Security Info=True; User ID=Dev0106Login;Password=SinSalabinMalaKazan1866; Connection Timeout=360";
            return constring;
        }

        public static int GetBDCommandTimeout()
        {
            return 360;
        }
    }
}
