using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP
{
    #region enDocNum
    public class enDocNum: Edl256.enParameters
    {
        public string DocTyp { get; set; }
        public string DocLet { get; set; }
        public string Doc { get; set; }
        public int DocPto { get; set; }
        public int DocNum { get; set; }
        public string Cai { get; set; }
        public DateTime CaiExp { get; set; }
    }
    #endregion

    #region dgDocNum
    public class dgDocNum : Edl256.dgRow
    {
        private string _doctyp;
        private string _descrip;
        private string _doclet;
        private string _doc;
        private int _docpto;
        private int _docnum;
        private bool _active;
        private string _cai="";
        private DateTime _caiexp;

        #region Properties
        public string Descrip
        {
            get { return _descrip; }
            set { _descrip = value; RaisePropertyChanged("Descrip"); }
        }
        public int DocNum
        {
            get { return _docnum; }
            set { _docnum = value; RaisePropertyChanged("DocNum"); }
        }
        public bool Active
        {
            get { return _active; }
            set { _active = value; RaisePropertyChanged("Active"); }
        }
        public string Cai
        {
            get { return _cai; }
            set { _cai = value; RaisePropertyChanged("Cai"); }
        }
        public DateTime CaiExp
        {
            get { return _caiexp; }
            set { _caiexp = value; RaisePropertyChanged("CaiExp"); }
        }
        #endregion

        #region Validation Unique
        public string DocTyp
        {
            get { return _doctyp; }
            set
            {
                _doctyp = value;
                RaisePropertyChanged("DocTyp");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string DocLet
        {
            get { return _doclet; }
            set
            {
                _doclet = value;
                RaisePropertyChanged("DocLet");
                RaisePropertyChanged("UniqueID");
            }
        }
        public string Doc
        {
            get { return _doc; }
            set
            {
                _doc = value;
                RaisePropertyChanged("Doc");
                RaisePropertyChanged("UniqueID");
            }
        }
        public int DocPto
        {
            get { return _docpto; }
            set
            {
                _docpto = value;
                RaisePropertyChanged("DocPto");
                RaisePropertyChanged("UniqueID");
            }
        }
        public override string UniqueID
        {
            get
            {
                return DocTyp+DocLet+Doc+DocPto.ToString();
            }
        }
        #endregion

        #region Validation IDataErrorInfo
        public override string CheckColumns(string ColumnName)
        {
            string ErrorMsg = "";
            switch (ColumnName)
            {
                case "DocTyp":
                    if (string.IsNullOrEmpty(DocTyp))
                        ErrorMsg = "DEBE SELECCIONAR EL TIPO DE COMPROBANTE";
                    break;
                case "DocLet":
                    if (string.IsNullOrEmpty(DocLet))
                        ErrorMsg = "DEBE ESPECIFICAR LA LETRA DEL COMPROBANTE";
                    break;
                case "DocPto":
                    if (DocPto < 1)
                        ErrorMsg = "DEBE INGRESAR EL PUNTO DE REGISTRACION";
                    break;
                case "DocNum":
                    if (DocNum < 1)
                        ErrorMsg = "DEBE INGRESAR EL NUMERO DEL COMPROBANTE";
                    break;
            }
            return ErrorMsg;
        }

        public override StringBuilder CompareColumns(StringBuilder error)
        {
            if ((DocLet == "Aa" || DocLet == "Bb" || DocLet == "Cc" || DocLet == "Rr") & string.IsNullOrEmpty(Cai))
            {
                error.Append((error.Length != 0 ? Environment.NewLine : "") + 
                    "DEBE ESPECIFICAR EL NUMERO DE CAI PARA ESTE TIPO DE COMPROBANTES");
            }
            return error;
        }
        #endregion
    }
    #endregion

    #region rgDocNum
    public class rgDocNum : Edl256.cmRegs
    {
        public Edl256.FullObservableCollection<dgDocNum> Detail = new Edl256.FullObservableCollection<dgDocNum>();

        #region ResetList
        public override void ResetList()
        {
            if (Detail != null) Detail.Clear();
        }
        #endregion

        #region DeleteItemList
        public override void DeleteItemList(Edl256.dgRow oRow, int currIndex)
        {
            Detail.RemoveAt(currIndex);
        }
        #endregion
    }
    #endregion
}
