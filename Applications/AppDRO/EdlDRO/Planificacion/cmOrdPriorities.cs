using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO
{
    public class enOrdPriorities
    {
        public int OrdPrioID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
    }

    public class cmOrdPriorities : Edl256.cmCRUD
    {
        private int _ordprioid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int _priorityini;
        private int _priorityend;
        private int _groupid;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int OrdPrioID
        {
            get { return _ordprioid; }
            set { _ordprioid = value; RaisePropertyChanged("OrdPrioID"); }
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
        public int PriorityIni
        {
            get { return _priorityini; }
            set { _priorityini = value; RaisePropertyChanged("PriorityIni"); }
        }
        public int PriorityEnd
        {
            get { return _priorityend; }
            set { _priorityend = value; RaisePropertyChanged("PriorityEnd"); }
        }
        public int GroupID
        {
            get { return _groupid; }
            set { _groupid = value; RaisePropertyChanged("GroupID"); }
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
    }
}
