using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Acreedores
{
    public class cmDocPayments : EdlERP.Finanzas.cmDocFincBInv
    {
        public bool EnabledRetGanancias;
        public bool EnabledRetIngBrutos;
        public decimal AmountRetGcia;
        public decimal AmountRetIngB;

        #region Fields
        private int _supplierid;
        private string _suppliername;
        private int _supppayid;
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
        #endregion

        public List<enParGanancias> ParGanancias = new List<enParGanancias>();
        public List<enParIngBrutos> ParIngBrutos = new List<enParIngBrutos>();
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
                SetRetGanancias();
                SetRetIngBrutos();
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
        private void SetRetGanancias()
        {
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)Entity;
            AmountRetGcia = 0;
            if (oSupplier.GciaInscID != 3)
            {
                DateTime ExcIni = Edl256.Helper.ConvertToDateTime(oSupplier.GciaExcIni);
                DateTime ExcEnd = Edl256.Helper.ConvertToDateTime(oSupplier.GciaExcEnd);
                decimal ExcPer = DocDate >= ExcIni & DocDate <= ExcEnd ? oSupplier.GciaExcPer : 0;
                if (ExcPer != 100)
                {
                    decimal AmountPayInv = 0;
                    if (oSupplier.GciaComm > 0) Math.Round(AmountPayInv * oSupplier.GciaComm / 100, 2);
                    if (AmountPayInv > 0)
                    {
                        enParGanancias ParGcias = new enParGanancias();
                        foreach (enParGanancias item in ParGanancias.Where(x => x.GciaTypeID == oSupplier.GciaTypeID & x.GciaInscID == oSupplier.GciaInscID))
                        {
                            if (oSupplier.GciaTypeID < 3)
                            {
                                ParGcias = item;
                                break;
                            }
                            else
                            {
                                if (AmountPayInv - item.MinimoNoImponible >= item.EscalaMinimo & AmountPayInv - item.MinimoNoImponible <= item.EscalaMaximo)
                                {
                                    ParGcias = item;
                                    break;
                                }
                            }
                        }
                        if (AmountPayInv >= ParGcias.MinimoNoImponible)
                        {
                            AmountRetGcia = Math.Round((ParGcias.AmountPayM + AmountPayInv - ParGcias.MinimoNoImponible -
                                ParGcias.EscalaMinimo) * ParGcias.Tasa / 100, 2) - ParGcias.AmountRetM - ParGcias.EscalaMontoFijo;
                            if (ExcPer > 0) Math.Round(AmountRetGcia * ExcPer / 100, 2);
                            if (AmountRetGcia < 0 || AmountRetGcia < ParGcias.MinimoRetencion) AmountRetGcia = 0;
                        }
                    }
                }
            }
        }
        #endregion

        #region SetRetIngBrutos
        private void SetRetIngBrutos()
        {
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)Entity;
            AmountRetIngB = 0;
            if (oSupplier.IngBTypeID != 3 & oSupplier.IngBTypeID != 6)
            {
                DateTime ExcIni = Edl256.Helper.ConvertToDateTime(oSupplier.IngBExcIni);
                DateTime ExcEnd = Edl256.Helper.ConvertToDateTime(oSupplier.IngBExcEnd);
                decimal ExcPer = DocDate >= ExcIni & DocDate <= ExcEnd ? oSupplier.IngBExcPer : 0;
                if (ExcPer != 100)
                {
                    decimal AmountPayInv = 0;
                    if (AmountPayInv > 0)
                    {

                    }
                }
            }
        }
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
