using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlWPF
{
    public class enPaperSize
    {
        public int PaperSizeID { get; set; }
        public string Name { get; set; }
    }

    public class cmPaperSize : Edl256.cmCRUD
    {
        private int _papersizeid;
        private string _name;
        private bool? _active;
        private bool? _enabled;
        private int _length;
        private int _width;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int PaperSizeID
        {
            get { return _papersizeid; }
            set { _papersizeid = value; RaisePropertyChanged("PaperSizeID"); }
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
        public int Length
        {
            get { return _length; }
            set { _length = value; RaisePropertyChanged("Length"); }
        }
        public int Width
        {
            get { return _width; }
            set { _width = value; RaisePropertyChanged("Width"); }
        }
    }
}
