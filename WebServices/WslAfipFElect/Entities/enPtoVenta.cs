using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WslInt
{
    public class enPtoVenta : enBaseInpc
    {
        #region Fields
        private string _bloqueado;
        private string _emisiontipo;
        private DateTime _fchbaja;
        private int _nro;
        #endregion

        #region Properties
        public string Bloqueado
        {
            get { return _bloqueado; }
            set { _bloqueado = value; RaisePropertyChanged("Bloqueado"); }
        }
        public string EmisionTipo
        {
            get { return _emisiontipo; }
            set { _emisiontipo = value; RaisePropertyChanged("EmisionTipo"); }
        }
        public DateTime FchBaja
        {
            get { return _fchbaja; }
            set { _fchbaja = value; RaisePropertyChanged("FchBja"); }
        }
        public int Nro
        {
            get { return _nro; }
            set { _nro = value; RaisePropertyChanged("Nro"); }
        }
        #endregion
    }
}
