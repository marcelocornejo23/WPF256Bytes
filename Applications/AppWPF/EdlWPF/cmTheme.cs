using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlWPF
{
    public class enTheme
    {
        public int ThemeID { get; set; }
        public string Name { get; set; }
    }

    public class cmTheme : Edl256.cmCRUD
    {
        private int _themeid;
        private string _name;
        private string _skin;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int ThemeID
        {
            get { return _themeid; }
            set { _themeid = value; RaisePropertyChanged("ThemeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public string Skin
        {
            get { return _skin; }
            set { _skin = value; RaisePropertyChanged("Skin"); }
        }
    }
}
