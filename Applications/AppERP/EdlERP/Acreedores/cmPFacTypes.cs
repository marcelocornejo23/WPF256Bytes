using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP.Acreedores
{
    public class enFacType
    {
        public int FacTypeID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public int InvTypeID { get; set; }
        public string AccAcrID { get; set; }
    }

    public class enFacTypeSupp
    {
        public int FacTypeID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public bool IsDefault { get; set; }
        public int InvTypeID { get; set; }
        public string InvTypeName { get; set; }
        public string AccAcrID { get; set; }
        public string AccAcrName { get; set; }
        public int GciaTypeID { get; set; }
        public string GciaTypeName { get; set; }
        public int OrdNum { get; set; }
    }
    public class cmFacType : Edl256.cmCRUD
    {
        private int _factypeid;
        private string _name;
        private bool? _active;
        private bool? _isdefault;
        private bool? _enabled;
        private int _invtypeid;
        private string _accacrid;
        private string _accacrname;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int FacTypeID
        {
            get { return _factypeid; }
            set { _factypeid = value; RaisePropertyChanged("FacTypeID"); }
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
        public bool? IsDefault
        {
            get { return _isdefault; }
            set { _isdefault = value; RaisePropertyChanged("IsDefault"); }
        }
        public bool? Enabled
        {
            get { return _enabled; }
            set { _enabled = value; RaisePropertyChanged("Enabled"); }
        }
        public string Flag
        {
            get
            {
                string retval = "";
                if (!(bool)_enabled) retval = "darkslategray";
                else
                {
                    if (_active != true) retval = "gray";
                }
                return retval;
            }
        }
        public int InvTypeID
        {
            get { return _invtypeid; }
            set { _invtypeid = value; RaisePropertyChanged("InvTypeID"); }
        }
        public string AccAcrID
        {
            get { return _accacrid; }
            set { _accacrid = value; RaisePropertyChanged("AccAcrID"); }
        }
        public string AccAcrName
        {
            get { return _accacrname; }
            set { _accacrname = value; RaisePropertyChanged("AccAcrName"); }
        }
    }
}
