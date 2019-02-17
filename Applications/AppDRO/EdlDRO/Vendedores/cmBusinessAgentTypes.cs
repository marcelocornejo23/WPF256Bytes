using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enBusinessAgentType
    {
        public int BAgentTypeID { get; set; }
        public string Name { get; set; }
    }

    public class cmBusinessAgentType : Edl256.cmCRUD
    {
        private int _bagenttypeid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int BAgentTypeID
        {
            get { return _bagenttypeid; }
            set { _bagenttypeid = value; RaisePropertyChanged("BAgentTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
