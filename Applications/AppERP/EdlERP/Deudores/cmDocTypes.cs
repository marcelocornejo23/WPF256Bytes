using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class enDocType
    {
        public int DocTypeID { get; set; }
        public string Name { get; set; }
    }

    public class cmDocType : Edl256.cmCRUD
    {
        private int _doctypeid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int DocTypeID
        {
            get { return _doctypeid; }
            set { _doctypeid = value; RaisePropertyChanged("DocTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
