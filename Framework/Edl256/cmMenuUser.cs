using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Edl256
{
    public class cmMenuUser : Edl256.cmBaseINPC
    {
        private int _userid;
        public int UserID
        {
            get { return _userid; }
            set { _userid = value; RaisePropertyChanged("UserID"); }
        }
    }

    #region dgMenuUser
    public class dgMenuUser : Edl256.dgRow
    {
        private int _userid;
        private int _padid;
        private string _padname;
        private int _padordnum;
        private int _menuid;
        private string _menuname;
        private int _menuordnum;
        private int _printtrayid;
        private int _locationid;
        private bool _isshortcut;
        private bool _isopen;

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

        public int MenuID
        {
            get { return _menuid; }
            set
            {
                _menuid = value;
                RaisePropertyChanged("MenuID");
                RaisePropertyChanged("UniqueID");
            }
        }

        #region Validation Unique
        public override string UniqueID
        {
            get
            {
                return UserID.ToString() + "*" + MenuID.ToString();
            }
        }
        #endregion
        public string MenuName
        {
            get { return _menuname; }
            set { _menuname = value; RaisePropertyChanged("MenuName"); }
        }
        public int PadID
        {
            get { return _padid; }
            set { _padid = value; RaisePropertyChanged("PadID"); }
        }
        public string PadName
        {
            get { return _padname; }
            set { _padname = value; RaisePropertyChanged("PadName"); }
        }
        public int PadOrdNum
        {
            get { return _padordnum; }
            set { _padordnum = value; RaisePropertyChanged("PadOrdNum"); }
        }
        public int MenuOrdNum
        {
            get { return _menuordnum; }
            set { _menuordnum = value; RaisePropertyChanged("MenuOrdNum"); }
        }
        public int PrintTrayID
        {
            get { return _printtrayid; }
            set { _printtrayid = value; RaisePropertyChanged("PrintTrayID");
                RaisePropertyChanged("Flag");
            }
        }
        public string Flag
        {
            get
            {
                return PrintTrayID > 0 ? "green" : "";
            }
        }
        public int LocationID
        {
            get { return _locationid; }
            set { _locationid = value; RaisePropertyChanged("LocationID"); }
        }
        public bool IsShortCut
        {
            get { return _isshortcut; }
            set { _isshortcut = value; RaisePropertyChanged("IsShortCut"); }
        }
        public bool IsOpen
        {
            get { return _isopen; }
            set { _isopen = value; RaisePropertyChanged("IsOpen"); }
        }
    }
    #endregion

    #region rgMenuUser
    public class rgMenuUser : Edl256.cmRegs
    {
        private int _userid;
        public int UserID
        {
            get { return _userid; }
            set { _userid = value; RaisePropertyChanged("UserID"); }
        }

        public Edl256.FullObservableCollection<dgMenuUser> Printers = new Edl256.FullObservableCollection<dgMenuUser>();
        public Edl256.FullObservableCollection<dgMenuUser> Detail = new Edl256.FullObservableCollection<dgMenuUser>();

        #region ResetList
        public override void ResetList()
        {
            if (Printers != null) Printers.Clear();
            if (Detail != null) Detail.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Detail.RemoveAt(currIndex);
        }
        #endregion

        #region DropItemList
        public override void DropItemList(Edl256.dgRow oRow, int prevIndex, int currIndex)
        {
            Detail.RemoveAt(prevIndex);
            Detail.Insert(currIndex, (dgMenuUser)oRow);
        }
        #endregion
    }
    #endregion
}
