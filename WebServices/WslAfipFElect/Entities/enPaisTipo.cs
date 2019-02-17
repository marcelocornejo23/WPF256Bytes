using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WslInt
{
    public class enPaisTipo : enBaseInpc
    {
        #region Fields
        private int _id;
        private string _desc;
        #endregion

        #region Properties
        public int Id
        {
            get { return _id; }
            set { _id = value; RaisePropertyChanged("Id"); }
        }
        public string Desc
        {
            get { return _desc; }
            set { _desc = value; RaisePropertyChanged("Desc"); }
        }
        #endregion
    }
}
