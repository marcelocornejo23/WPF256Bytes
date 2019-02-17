using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WslInt
{
    public class enConceptoTipo : enBaseInpc
    {
        #region Fields
        private int _id;
        private string _desc;
        private DateTime _fchdesde;
        private DateTime _fchhasta;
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
        public DateTime FchDesde
        {
            get { return _fchdesde; }
            set { _fchdesde = value; RaisePropertyChanged("FchDesde"); }
        }
        public DateTime FchHasta
        {
            get { return _fchhasta; }
            set { _fchhasta = value; RaisePropertyChanged("FchHasta"); }
        }
        #endregion
    }
}
