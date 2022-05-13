using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlDRO.Trazabilidad
{
    #region rfTransacInf
    public class rfTransacInf : Edl256.cmReps
    {
        public int SerialID { get; set; }
        public int ErrorID { get; set; }

        private string _errstate;
        private string _doc;
        private int _docpto;
        private int _docnum;
        private Int64 _transnum;
        public string ErrState
        {
            get { return _errstate; }
            set { _errstate = value; RaisePropertyChanged("ErrState"); }
        }
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }
        public int DocNum
        {
            get { return _docnum; }
            set { _docnum = value; RaisePropertyChanged("DocNum"); }
        }
        public Int64 TransNum
        {
            get { return _transnum; }
            set { _transnum = value; RaisePropertyChanged("TransNum"); }
        }
    }
    #endregion

    #region rpTransacInfdDet
    public class rpTransacInfDet
    {
        public string Doc { get; set; }
        public int DocID { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public DateTime DocDate { get; set; }
        public Int64 TransNum { get; set; }
        public DateTime CreDate { get; set; }
        public string Convenio { get; set; }
        public string f_evento { get; set; }
        public string h_evento { get; set; }
        public string id_evento { get; set; }
        public string evento { get; set; }
        public string ErrMsg { get; set; }
        public string State { get; set; }
        public int OperadorID { get; set; }
        public string Operador { get; set; }
        public string GLN { get; set; }
        public string CUIT { get; set; }
        public int EntidadID { get; set; }
        public string Entidad { get; set; }
        public string n_remito { get; set; }
        public string n_factura { get; set; }
        public int SerialID { get; set; }
        public string GTIN { get; set; }
        public string numero_serial { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Detail { get; set; }
        public string lote { get; set; }
        public string vencimiento { get; set; }
        public string ErrState { get; set; }
    }
    #endregion

    #region rpTransacErrSum
    public class rpTransacErrSum
    {
        public string ErrState { get; set; }
        public int ErrorID { get; set; }
        public string Description { get; set; }
        public string Doc { get; set; }
        public int Series { get; set; }
    }
    #endregion
}
