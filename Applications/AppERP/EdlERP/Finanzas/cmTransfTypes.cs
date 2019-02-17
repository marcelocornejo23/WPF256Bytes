using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EdlERP
{
    public class enTransfType
    {
        public int TTypeID { get; set; }
        public string Name { get; set; }
    }

    public class cmTransfType : Edl256.cmCRUD
    {
        private int _ttypeid;
        private string _name;
        private int _bexpid;
        private bool? _ich;

        [Edl256.Help(HelpText = "PrimaryKey")]
        public int TTypeID
        {
            get { return _ttypeid; }
            set { _ttypeid = value; RaisePropertyChanged("TTypeID"); }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
        public int BExpID
        {
            get { return _bexpid; }
            set { _bexpid = value; RaisePropertyChanged("BExpID"); }
        }
        public bool? Ich
        {
            get { return _ich; }
            set { _ich = value; RaisePropertyChanged("Ich"); }
        }
    }
}
