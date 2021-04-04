using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enServiceType
    {
        public int ServiceTypeID { get; set; }
        public string Name { get; set; }
        public string ServiceCode { get; set; }
    }

    public class cmServiceType : Edl256.cmCRUD
    {
        private int _servicetypeid;
        private string _name;
        private string _servicecode;
        private int _shiptypeid;
        private int _coldtype;
        private bool? _urgent;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ServiceTypeID
        {
            get { return _servicetypeid; }
            set { _servicetypeid = value; RaisePropertyChanged("ServiceTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string ServiceCode
        {
            get { return _servicecode; }
            set { _servicecode = value; RaisePropertyChanged("ServiceCode"); }
        }
        public int ShipTypeID
        {
            get { return _shiptypeid; }
            set { _shiptypeid = value; RaisePropertyChanged("ShipTypeID"); }
        }
        public int ColdType
        {
            get { return _coldtype; }
            set { _coldtype = value; RaisePropertyChanged("ColdType"); }
        }
        public bool? Urgent
        {
            get { return _urgent; }
            set { _urgent = value; RaisePropertyChanged("Urgent"); }
        }

    }
}
