using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    #region enMenu
    public class enMenu
    {
        public int MenuID { get; set; }
        public string Name { get; set; }
        public int OrdNum { get; set; }
    }
    #endregion

    #region cmMenu
    public class cmMenu : Edl256.cmBaseINPC
    {
        private int _padid;
        private string _padmenu;
        private int _padordnum;
        private int _menuid;
        private string _submenu;
        private string _header;
        private string _assemblyname;
        private string _parentcontrol;
        private string _usercontrol;
        private string _icon;
        private string _parameter;
        private int _accessfilterid;
        private string _accessfiltername;
        private string _note;
        private int _ordnum;
        public int PadID
        {
            get { return _padid; }
            set { _padid = value; RaisePropertyChanged("PadID"); }
        }
        public string PadMenu
        {
            get { return _padmenu; }
            set { _padmenu = value; RaisePropertyChanged("PadMenu"); }
        }
        public int PadOrdNum
        {
            get { return _padordnum; }
            set { _padordnum = value; RaisePropertyChanged("PadOrdNum"); }
        }
        public int MenuID
        {
            get { return _menuid; }
            set { _menuid = value; RaisePropertyChanged("MenuID"); }
        }
        public string SubMenu
        {
            get { return _submenu; }
            set { _submenu = value; RaisePropertyChanged("SubMenu"); }
        }
        public string Header
        {
            get { return _header; }
            set { _header = value; RaisePropertyChanged("Header"); }
        }
        public string AssemblyName
        {
            get { return _assemblyname; }
            set { _assemblyname = value; RaisePropertyChanged("AssemblyName"); }
        }
        public string ParentControl
        {
            get { return _parentcontrol; }
            set { _parentcontrol = value; RaisePropertyChanged("ParentControl"); }
        }
        public string UserControl
        {
            get { return _usercontrol; }
            set { _usercontrol = value; RaisePropertyChanged("UserControl"); }
        }
        public string Icon
        {
            get { return _icon; }
            set { _icon = value; RaisePropertyChanged("Icon"); }
        }
        public string Parameter
        {
            get { return _parameter; }
            set { _parameter = value; RaisePropertyChanged("Parameter"); }
        }
        public int AccessFilterID
        {
            get { return _accessfilterid; }
            set { _accessfilterid = value; RaisePropertyChanged("AccessFilterID"); }
        }
        public string AccessFilterName
        {
            get { return _accessfiltername; }
            set { _accessfiltername = value; RaisePropertyChanged("AccessFilterName"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
        public int OrdNum
        {
            get { return _ordnum; }
            set { _ordnum = value; RaisePropertyChanged("OrdNum"); }
        }
    }
    #endregion

    #region dgMenu
    public class dgMenu : Edl256.dgRow
    {
        public int PadID { get; set; }
        public string PadName { get; set; }
        public int PadOrdNum { get; set; }
        public int MenuID { get; set; }
        public string Header { get; set; }
        public string AssemblyName { get; set; }
        public string ParentControl { get; set; }
        public string Icon { get; set; }

        private string _submenu = "";
        public string SubMenu
        {
            get { return _submenu; }
            set { _submenu = value; RaisePropertyChanged("SubMenu"); }
        }

        private int _accessfilterid = 0;
        public int AccessFilterID
        {
            get { return _accessfilterid; }
            set { _accessfilterid = value; RaisePropertyChanged("AccessFilterID"); }
        }
        public string AccessFilterName { get; set; }
        private string _note = "";
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }

        #region Validation Unique
        private string _usercontrol;
        public string UserControl
        {
            get { return _usercontrol; }
            set
            {
                _usercontrol = value;
                RaisePropertyChanged("UserControl");
                RaisePropertyChanged("UniqueID");
            }
        }

        private string _parameter = "";
        public string Parameter
        {
            get { return _parameter; }
            set
            {
                _parameter = value;
                RaisePropertyChanged("Parameter");
                RaisePropertyChanged("UniqueID");
            }
        }

        public override string UniqueID
        {
            get
            {
                return (String.IsNullOrEmpty(UserControl) ? "" : UserControl) + "*" + (String.IsNullOrEmpty(Parameter) ? "" : Parameter);
            }
        }
        #endregion

        #region Implementacion IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "Header":
                    if (string.IsNullOrEmpty(Header))
                        ErrorMsg = "LA DESCRIPCION NO PUEDE QUEDAR VACIA";
                    break;
                case "UserControl":
                    if (string.IsNullOrEmpty(Icon))
                        ErrorMsg = "DEBE INGESAR EL NOMBRE DEL USERCONTROL";
                    break;
                case "Icon":
                    if (string.IsNullOrEmpty(Icon))
                        ErrorMsg = "DEBE ESPECIFICAR EL NOMBRE DEL ICONO";
                    break;
                case "OrdNum":
                    if (OrdNum == 0)
                        ErrorMsg = "DEBE ESTABLECER EL ORDEN";
                    break;
            }
            return ErrorMsg;
        }
        #endregion
    }
    #endregion

    #region rgMenu
    public class rgMenu : Edl256.cmRegs
    {
        private int _padid;
        public int PadID
        {
            get { return _padid; }
            set { _padid = value; RaisePropertyChanged("PadID"); }
        }

        public Edl256.FullObservableCollection<dgMenu> Detail = new Edl256.FullObservableCollection<dgMenu>();

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Detail.RemoveAt(currIndex);
        }
        #endregion

        #region DuplicateItemList
        public override void DuplicateItemList(Edl256.dgRow oRow)
        {
            dgMenu obj = new dgMenu();
            Edl256.InpcHelper.CopyObject((dgMenu)oRow, obj);
            Detail.Add(obj);
        }
        #endregion

        #region DropItemList
        public override void DropItemList(Edl256.dgRow oRow, int prevIndex, int currIndex)
        {
            Detail.RemoveAt(prevIndex);
            Detail.Insert(currIndex, (dgMenu)oRow);
        }
        #endregion
    }
    #endregion

    #region rfMenu
    public class rfMenu : Edl256.cmReps
    {
        private int _padid;
        public int PadID
        {
            get { return _padid; }
            set { _padid = value; RaisePropertyChanged("PadID"); }
        }
    }
    #endregion
}
