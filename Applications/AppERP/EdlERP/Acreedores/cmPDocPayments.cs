using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Acreedores
{
    public class cmDocPayments : EdlERP.Finanzas.cmDocFincBInv
    {
        #region Fields
        private int _supplierid;
        private string _suppliername;
        private int _supppayid;
        private int _gciatypeid;
        private int _gciainscid;
        private decimal _gciacomm;
        private bool _enabledretganancias;
        private bool _enabledretingbrutos;
        #endregion

        #region Properties
        public int SupplierID
        {
            get { return _supplierid; }
            set { _supplierid = value; RaisePropertyChanged("SupplierID"); }
        }
        public string SupplierName
        {
            get { return _suppliername; }
            set { _suppliername = value; RaisePropertyChanged("SupplierName"); }
        }
        public int SuppPayID
        {
            get { return _supppayid; }
            set { _supppayid = value; RaisePropertyChanged("SuppPayID"); }
        }
        public int GciaTypeID
        {
            get { return _gciatypeid; }
            set { _gciatypeid = value; RaisePropertyChanged("GciaTypeID"); }
        }
        public int GciaInscID
        {
            get { return _gciainscid; }
            set { _gciainscid = value; RaisePropertyChanged("GciaInscID"); }
        }
        public decimal GciaComm
        {
            get { return _gciacomm; }
            set { _gciacomm = value; RaisePropertyChanged("GciaComm"); }
        }
        public bool EnabledRetGanancias
        {
            get { return _enabledretganancias; }
            set { _enabledretganancias = value; RaisePropertyChanged("EnabledRetGanancias"); }
        }
        public bool EnabledRetIngBrutos
        {
            get { return _enabledretingbrutos; }
            set { _enabledretingbrutos = value; RaisePropertyChanged("EnabledRetIngBrutos"); }
        }
        #endregion

        public List<enParGanancias> ParGanancias = new List<enParGanancias>();
        public cmRetGanancias RetGanancias = new cmRetGanancias();
        public List<cmRetIngBrutos> RetIngBrutos = new List<cmRetIngBrutos>();
        public cmDocPayments()
        {
            Entity = new EdlERP.cmSupplier();
        }

        #region SetTotal
        public override void SetTotal()
        {
            AmountVar = CashsBook.Where(x => x.CashID == 0).Sum(x => x.Amount);
            Amount = SumChecTTot + SumChecPTot + SumTranPTot + SumTaxesTot + SumCashsTot;
            AmountDif = Amount - Invoices.Sum(x => x.AmountPag);
            UpdEntry();
            SetAccRel();
        }
        #endregion

        #region UpdEntry
        public decimal subtotal = 0;
        public override void UpdEntry()
        {
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                // Subdiario Financiero
                SubDiaID = 2;
                EntDate = DocDate;
                EntDesc = DocTyp + DocLet + Edl256.Helper.StrZero(DocPto, 4) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(SupplierID, 5) + ") " + SupplierName;
                if (DocTyp != "" & Amount != 0)
                {
                    SetEntry(DocTyp, Amount, 0, null, ValEntry());
                }
            }
        }
        #endregion

        #region SetRetGanancias
        #endregion

        #region SetRetIngBrutos
        #endregion

        #region ResetList
        public override void ResetList()
        {
            BaseResetList();
            FincResetList();
            if (Invoices != null) Invoices.Clear();
            if (AccRel != null) AccRel.Clear();
            if (ParGanancias != null) ParGanancias.Clear();
            if (RetIngBrutos != null) RetIngBrutos.Clear();
        }
        #endregion
    }
}
