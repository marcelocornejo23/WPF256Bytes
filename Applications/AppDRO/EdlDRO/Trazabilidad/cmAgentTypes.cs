using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enAgentType
    {
        public int ATypeID { get; set; }
        public string Name { get; set; }
    }

    public class cmAgentType : Edl256.cmCRUD
    {
        private int _atypeid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ATypeID
        {
            get { return _atypeid; }
            set { _atypeid = value; RaisePropertyChanged("ATypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
