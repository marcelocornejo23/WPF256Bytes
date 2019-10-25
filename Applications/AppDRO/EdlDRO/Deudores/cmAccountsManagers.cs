using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enAccountsManager
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
        public bool Active { get; set; }
    }

    public class dgAccountsManager : Edl256.dgRow
    {
        private int _userid;
        private string _username;
        private bool? _active;

        #region Properties
        public string UserName
        {
            get { return _username; }
            set { _username = value; RaisePropertyChanged("UserName"); }
        }
        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        #endregion

        #region Validation Unique
        public int UserID
        {
            get { return _userid; }
            set
            {
                _userid = value;
                RaisePropertyChanged("UserID");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return UserID.ToString();
            }
        }
        #endregion

        #region IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "UserID":
                    if (UserID == 0 & Active != null)
                        ErrorMsg = "DEBE SELECCIONAR EL AGENTE DE CUENTA";
                    break;
                case "Active":
                    if (UserID != 0 & Active == null)
                        ErrorMsg = "EL AGENTE DEBE ESTAR ACTIVAD O DESACTIVADO";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }

    public class rgAccountsManager : Edl256.cmRegs
    {
        public Edl256.FullObservableCollection<dgAccountsManager> Users = new Edl256.FullObservableCollection<dgAccountsManager>();

        #region ResetList
        public override void ResetList()
        {
            if (Users != null) Users.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Users.RemoveAt(currIndex);
        }
        #endregion
    }
}
