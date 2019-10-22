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

    #region AccountsManagersCust
    public class daAccountsManagersCust : Bdl256.bdGetCollection
    {
        public daAccountsManagersCust()
        {
            spGetList = "[sal].[uspGetAccountsManagersCust]";
        }
    }
    #endregion
}
