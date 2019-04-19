using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO.Trazabilidad
{
    public class enPanelGroup
    {
        public int PanelGroupID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
    }

    public class cmPanelGroup : Edl256.cmCRUD
    {
        private int _panelgroupid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int _ordnum;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int PanelGroupID
        {
            get { return _panelgroupid; }
            set { _panelgroupid = value; RaisePropertyChanged("PanelGroupID"); }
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
        public int OrdNum
        {
            get { return _ordnum; }
            set { _ordnum = value; RaisePropertyChanged("OrdNum"); }
        }
    }
}
