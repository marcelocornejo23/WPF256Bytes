using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class enGciasRegimen
    {
        public int GciaTypeID { get; set; }
        public string Name { get; set; }
        public string Note { get; set; }
    }

    public class enGciasInscType
    {
        public int GciaInscID { get; set; }
        public string Name { get; set; }
    }

    public class cmGciasRegimen : Edl256.cmCRUD
    {
        private int _gciatypeid;
        private string _name;
        private string _note;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int GciaTypeID
        {
            get { return _gciatypeid; }
            set { _gciatypeid = value; RaisePropertyChanged("GciaTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string Note
        {
            get { return _note; }
            set { _note = value; RaisePropertyChanged("Note"); }
        }
    }
}
