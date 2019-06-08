using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class enInscGciasType
    {
        public int GciaTypeID { get; set; }
        public string Name { get; set; }
    }

    public class enGciasInscType
    {
        public int GciaInscID { get; set; }
        public string Name { get; set; }
    }

    public class cmInscGciasType : Edl256.cmCRUD
    {
        private int _gciatypeid;
        private string _name;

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
    }
}
