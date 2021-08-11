using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.Ventas
{
    public class enPriceListType
    {
        public int PListTypeID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public int GroupID { get; set; }
    }

    public class cmPriceListType : Edl256.cmCRUD
    {
        private int _plisttypeid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int _groupid;
        private string _groupname;
        private int _priority;
        private DateTime _dateini;
        private DateTime _dateend;
        private int _plistid;
        private bool? _applyptope;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int PListTypeID
        {
            get { return _plisttypeid; }
            set { _plisttypeid = value; RaisePropertyChanged("PListTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public bool? Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public bool? Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public int GroupID
        {
            get { return _groupid; }
            set { _groupid = value; RaisePropertyChanged("GroupID"); }
        }
        public string GroupName
        {
            get { return _groupname; }
            set { _groupname = value; RaisePropertyChanged("GroupName"); }
        }
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; RaisePropertyChanged("Priority"); }
        }
        public DateTime DateIni
        {
            get { return _dateini; }
            set { _dateini = value; RaisePropertyChanged("DateIni"); }
        }
        public DateTime DateEnd
        {
            get { return _dateend; }
            set { _dateend = value; RaisePropertyChanged("DateEnd"); }
        }
        public int PListID
        {
            get { return _plistid; }
            set { _plistid = value; RaisePropertyChanged("PListID"); }
        }
        public bool? ApplyPTope
        {
            get { return _applyptope; }
            set { _applyptope = value; RaisePropertyChanged("ApplyPTope"); }
        }
    }
}
