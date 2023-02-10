using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enTemplate
    {
        public int TemplateID { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public string BarTitle { get; set; }
        public string CntMain { get; set; }
        public string CntChild { get; set; }
    }

    public class cmTemplate : Edl256.cmCRUD
    {
        private int _templateid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private string _bartitle;
        private string _cntmain;
        private string _cntchild;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int TemplateID
        {
            get { return _templateid; }
            set { _templateid = value; RaisePropertyChanged("TemplateID"); }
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
        public string BarTitle
        {
            get { return _bartitle; }
            set { _bartitle = value; RaisePropertyChanged("BarTitle"); }
        }
        public string CntMain
        {
            get { return _cntmain; }
            set { _cntmain = value; RaisePropertyChanged("CntMain"); }
        }
        public string CntChild
        {
            get { return _cntchild; }
            set { _cntchild = value; RaisePropertyChanged("CntChild"); }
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
