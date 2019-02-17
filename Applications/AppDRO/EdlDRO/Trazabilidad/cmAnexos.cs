using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlDRO
{
    public class enAnexo
    {
        public int AnexoID { get; set; }
        public string Name { get; set; }
    }

    public class cmAnexo : Edl256.cmCRUD
    {
        private int _anexoid;
        private string _name;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int AnexoID
        {
            get { return _anexoid; }
            set { _anexoid = value; RaisePropertyChanged("AnexoID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
    }
}
