using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalDRO
{
    public class daAccountsManagers : Bdl256.bdRegs
    {
        public daAccountsManagers()
        {
            spGetList = "[sal].[uspGetAccountsManagers]";
            spGetData = "[sal].[uspGetRegsAccountsManagers]";
            spUpdData = "[sal].[uspUpdRegsAccountsManagers]";
        }
    }

    #region AccountsMangersCust
    public class daAccountsMangersCust : Bdl256.bdGetCollection
    {
        public daAccountsMangersCust()
        {
            spGetList = "[sal].[uspGetAccountsMangersCust]";
        }
    }
    #endregion
}
