using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enEventGroup
    {
        public int EventGroupID { get; set; }
        public string Name { get; set; }
        public int TransTypeID { get; set; }
    }

    public class cmEventGroup : Edl256.cmCRUD
    {
        private int _eventgroupid;
        private string _name;
        private int _transtypeid;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int EventGroupID
        {
            get { return _eventgroupid; }
            set { _eventgroupid = value; RaisePropertyChanged("EventGroupID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public int TransTypeID
        {
            get { return _transtypeid; }
            set { _transtypeid = value; RaisePropertyChanged("TransTypeID"); }
        }
    }
}
