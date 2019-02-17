using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enEventType
    {
        public int EventTypeID { get; set; }
        public string Name { get; set; }
        public string DocType { get; set; }
    }

    public class cmEventType : Edl256.cmCRUD
    {
        private int _eventtypeid;
        private string _name;
        private string _doctype;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int EventTypeID
        {
            get { return _eventtypeid; }
            set { _eventtypeid = value; RaisePropertyChanged("EventTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string DocType
        {
            get { return _doctype; }
            set { _doctype = value; RaisePropertyChanged("DocType"); }
        }
    }
}
