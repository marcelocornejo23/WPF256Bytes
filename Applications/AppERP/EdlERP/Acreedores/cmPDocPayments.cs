using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdlERP.Acreedores
{
    public class cmDocPayments : EdlERP.Finanzas.cmDocFincBInv
    {
        #region Properties
        public bool EnabledRetGanancias;
        public bool EnabledRetIngBrutos;
        public int DocPtoRetGcia;
        public int DocPtoRetIngB;
        public decimal AmountRetGcia;
        public decimal AmountRetIngB;
        private int GciaTypeIDHonorarios = 116;
        private int GciaInscIDExento = 3;
        #endregion

        #region Fields
        private int _supplierid;
        private string _suppliername;
        private int _supppayid;
        private string _supppayname;
        private bool? _retmanual;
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
        public string SuppPayName
        {
            get { return _supppayname; }
            set { _supppayname = value; RaisePropertyChanged("SuppPayName"); }
        }
        public bool? RetManual
        {
            get { return _retmanual; }
            set { _retmanual = value; RaisePropertyChanged("RetManual"); }
        }
        #endregion

        public List<enParGanancias> ParGanancias = new List<enParGanancias>();
        public List<enParIngBrutos> ParIngBrutos = new List<enParIngBrutos>();
        public List<cmRetPasGanancias> RetGanancias = new List<cmRetPasGanancias>();
        public List<cmRetPasIngBrutos> RetIngBrutos = new List<cmRetPasIngBrutos>();
        public List<enRetDocNum> RetDocNums = new List<enRetDocNum>();
        public cmDocPayments()
        {
            DocTyp = "OP";
            DocLet = "X";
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
            if (Edl256.Helper.ConvertToBool(InEdition))
            {
                if (SumChecTTot + SumChecPTot + SumTranPTot + SumTaxesTot + SumCashsTot > 0 || SumAmountPag>0)
                {
                    SetRetGanancias();
                    SetRetIngBrutos();
                }
                AmountVar = CashsBook.Where(x => x.CashID == 0).Sum(x => x.Amount);
                Amount = SumChecTTot + SumChecPTot + SumTranPTot + SumTaxesTot + SumCashsTot;
                AmountDif = Amount - Invoices.Sum(x => x.AmountPag);
            }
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
                EntDesc = DocTyp + DocLet + Edl256.Helper.StrZero(DocPto, 5) + Edl256.Helper.StrZero(DocNum, 8) + " (" + Edl256.Helper.StrZero(SupplierID, 5) + ") " + SupplierName;
                if (DocTyp != "")
                {
                    if (Amount != 0)
                        SetEntry(DocTyp, Amount, 0, 0, null, ValEntry());
                    else
                    {
                        EntriesDetail.Clear();
                    }
                }
            }
        }
        #endregion

        #region SetRetGanancias
        private void SetRetGanancias()
        {
            if ((bool)!RetManual)
            {
                RetGanancias.Clear();
                EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)Entity;
                AmountRetGcia = 0;
                decimal AmountGrav = 0;
                decimal Tasa = 0;
                if (oSupplier.GciaInscID != GciaInscIDExento)
                {
                    DateTime ExcIni = Edl256.Helper.ConvertToDateTime(oSupplier.GciaExcIni);
                    DateTime ExcEnd = Edl256.Helper.ConvertToDateTime(oSupplier.GciaExcEnd);
                    decimal ExcPer = DocDate >= ExcIni & DocDate <= ExcEnd ? oSupplier.GciaExcPer : 0;
                    if (ExcPer != 100)
                    {
                        decimal AmountPayInv = 0;
                        foreach (EdlERP.Finanzas.dgInvoices item in Invoices)
                        {
                            if (item.AmountPag != 0 & item.Doc.Substring(2, 1) != "X")
                            {
                                decimal PerPag = item.AmountPag * 100 / item.AmountDoc;
                                decimal AmountTax = (item.AmountTax + item.AmountIvc) * PerPag / 100;
                                AmountPayInv += item.AmountPag - AmountTax;
                            }
                        }
                        if (oSupplier.GciaComm > 0) AmountPayInv = Math.Round(AmountPayInv * oSupplier.GciaComm / 100, 2);
                        if (AmountPayInv > 0)
                        {
                            enParGanancias ParGcias = new enParGanancias();
                            foreach (enParGanancias item in ParGanancias.Where(x => x.GciaTypeID == oSupplier.GciaTypeID & x.GciaInscID == oSupplier.GciaInscID))
                            {
                                if (oSupplier.GciaTypeID != GciaTypeIDHonorarios)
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
                            Tasa = ParGcias.Tasa;
                            // aplica si el pago actual + los pagos acumulados del mes superan el minimo imponible
                            if (AmountPayInv + ParGcias.AmountPayM >= ParGcias.MinimoNoImponible)
                            {
                                AmountRetGcia = Math.Round((ParGcias.AmountPayM + AmountPayInv - ParGcias.MinimoNoImponible -
                                    ParGcias.EscalaMinimo) * ParGcias.Tasa / 100, 2) - ParGcias.AmountRetM + ParGcias.EscalaMontoFijo;

                                if (ExcPer > 0) AmountRetGcia = Math.Round(AmountRetGcia * ExcPer / 100, 2);
                                if (AmountRetGcia < 0 || AmountRetGcia < ParGcias.MinimoRetencion) AmountRetGcia = 0;

                                AmountGrav = AmountRetGcia == 0 ? 0 : Math.Round(AmountRetGcia * 100 / ParGcias.Tasa, 2);
                                int DocNumRetGcia = 0;
                                foreach (enRetDocNum iret in RetDocNums)
                                {
                                    if (iret.TaxID == 0)
                                    {
                                        DocNumRetGcia = iret.DocNum;
                                        break;
                                    }
                                }
                                if (AmountRetGcia > 0)
                                {
                                    RetGanancias.Add(new cmRetPasGanancias()
                                    {
                                        DocPto = DocPtoRetGcia,
                                        DocNum = DocNumRetGcia,
                                        GciaTypeID = ParGcias.GciaTypeID,
                                        GciaInscID = ParGcias.GciaInscID,
                                        GciaComm = oSupplier.GciaComm,
                                        Tasa = ParGcias.Tasa,
                                        MinimoNoImponible = ParGcias.MinimoNoImponible,
                                        EscalaMinimo = ParGcias.EscalaMinimo,
                                        EscalaMaximo = ParGcias.EscalaMaximo,
                                        EscalaMontoFijo = ParGcias.EscalaMontoFijo,
                                        AmountPayM = ParGcias.AmountPayM,
                                        AmountRetM = ParGcias.AmountRetM,
                                        AmountPay = AmountPayInv,
                                        AmountRet = AmountRetGcia
                                    });
                                }
                            }
                        }
                        TaxesBook.Where(x => x.TaxTypeID == TaxTypeGciaID)
                            .Update(x => x.AmountGrav = AmountGrav)
                            .Update(x => x.Tasa = Tasa)
                            .Update(x => x.Amount = AmountRetGcia);
                    }
                }
            }
        }
        #endregion

        #region SetRetIngBrutos
        private void SetRetIngBrutos()
        {
            if ((bool)!RetManual)
            {
                RetIngBrutos.Clear();
                EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)Entity;
                AmountRetIngB = 0;
                if (oSupplier.IngBTypeID != 3 & oSupplier.IngBTypeID != 6)
                {
                    bool IBAutoRetencion = (bool)oSupplier.IBAutoRetencion;
                    if (!IBAutoRetencion)
                    {
                        decimal AmountPayInv = 0;
                        foreach (EdlERP.Finanzas.dgInvoices item in Invoices)
                        {
                            if (item.AmountPag != 0 & item.Doc.Substring(2, 1) != "X")
                            {
                                decimal PerPag = item.AmountPag * 100 / item.AmountDoc;
                                decimal AmountTax = item.AmountTax * PerPag / 100;
                                AmountPayInv += item.AmountPag - AmountTax;
                            }
                        }
                        foreach (EdlERP.Finanzas.dgTaxesBook item in TaxesBook)
                        {
                            if (item.TaxTypeID == TaxTypeIngBID)
                            {
                                item.AmountGrav = 0;
                                item.Amount = 0;
                            }
                        }
                        if (AmountPayInv > 0)
                        {
                            int RetIngBIndex = 0;
                            foreach (EdlERP.Finanzas.dgTaxesBook item in TaxesBook)
                            {
                                if (item.TaxTypeID == TaxTypeIngBID & item.Tasa > 0)
                                {
                                    // la retencion de ib se aplica si se supera el minimo
                                    // pero el minimo no se resta del monto gravado
                                    int TaxID = item.TaxID;
                                    DateTime ExcIni = Edl256.Helper.ConvertToDateTime(ParIngBrutos.Where(x => x.TaxID == TaxID).Select(x => x.ExcIniDate).First());
                                    DateTime ExcEnd = Edl256.Helper.ConvertToDateTime(ParIngBrutos.Where(x => x.TaxID == TaxID).Select(x => x.ExcEndDate).First());
                                    decimal ExcPer = DocDate >= ExcIni & DocDate <= ExcEnd ? ParIngBrutos.Where(x => x.TaxID == TaxID).Select(x => x.ExcPercent).First() : 0;
                                    if (ExcPer != 100)
                                    {
                                        decimal AmountGrav = AmountPayInv;
                                        decimal AmountTax = 0;
                                        decimal AmountMin = ParIngBrutos.Where(x => x.TaxID == TaxID).Select(x => x.IMin1Ret).First();
                                        if (AmountGrav >= AmountMin)
                                        {
                                            AmountTax = Math.Round(AmountGrav * item.Tasa / 100, 2, MidpointRounding.AwayFromZero);
                                        }
                                        item.AmountGrav = AmountGrav;
                                        item.Amount = AmountTax;
                                        int DocNumRetIngB = 0;
                                        foreach (enRetDocNum iret in RetDocNums)
                                        {
                                            if (item.TaxID == iret.TaxID)
                                            {
                                                DocNumRetIngB = iret.DocNum;
                                                break;
                                            }
                                        }
                                        if (AmountTax > 0)
                                        {
                                            RetIngBIndex += 1;
                                            RetIngBrutos.Add(new cmRetPasIngBrutos()
                                            {
                                                DocPto = DocPtoRetIngB,
                                                DocNum = DocNumRetIngB,
                                                Item = RetIngBIndex,
                                                IngBTypeID = oSupplier.IngBTypeID,
                                                TaxID = item.TaxID,
                                                Tasa = item.Tasa,
                                                Coeficiente = item.Coeficiente,
                                                Minimo = AmountMin,
                                                AmountPay = AmountGrav,
                                                AmountRet = AmountTax
                                            });
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        //private void SetRetIngBrutos()
        //{
        //    if ((bool)!RetManual)
        //    {
        //        RetIngBrutos.Clear();
        //        EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)Entity;
        //        AmountRetIngB = 0;
        //        if (oSupplier.IngBTypeID != 3 & oSupplier.IngBTypeID != 6)
        //        {
        //            DateTime ExcIni = Edl256.Helper.ConvertToDateTime(oSupplier.IngBExcIni);
        //            DateTime ExcEnd = Edl256.Helper.ConvertToDateTime(oSupplier.IngBExcEnd);
        //            decimal ExcPer = DocDate >= ExcIni & DocDate <= ExcEnd ? oSupplier.IngBExcPer : 0;
        //            if (ExcPer != 100)
        //            {
        //                decimal AmountPayInv = 0;
        //                foreach (EdlERP.Finanzas.dgInvoices item in Invoices)
        //                {
        //                    if (item.AmountPag != 0 & item.Doc.Substring(2, 1) != "X")
        //                    {
        //                        decimal PerPag = item.AmountPag * 100 / item.AmountDoc;
        //                        decimal AmountTax = item.AmountTax * PerPag / 100;
        //                        AmountPayInv += item.AmountPag - AmountTax;
        //                    }
        //                }
        //                foreach (EdlERP.Finanzas.dgTaxesBook item in TaxesBook)
        //                {
        //                    if (item.TaxTypeID == TaxTypeIngBID)
        //                    {
        //                        item.AmountGrav = 0;
        //                        item.Amount = 0;
        //                    }
        //                }
        //                if (AmountPayInv > 0)
        //                {
        //                    int RetIngBIndex = 0;
        //                    foreach (EdlERP.Finanzas.dgTaxesBook item in TaxesBook)
        //                    {
        //                        if (item.TaxTypeID == TaxTypeIngBID & item.Tasa > 0)
        //                        {
        //                            // la retencion de ib se aplica si se supera el minimo
        //                            // pero el minimo no se resta del monto gravado
        //                            int TaxID = item.TaxID;
        //                            decimal AmountGrav = AmountPayInv;
        //                            decimal AmountTax = 0;
        //                            decimal AmountMin = ParIngBrutos.Where(x => x.TaxID == TaxID).Select(x => x.IMin1Ret).First();
        //                            if (AmountGrav >= AmountMin)
        //                            {
        //                                AmountTax = Math.Round(AmountGrav * item.Tasa / 100, 2, MidpointRounding.AwayFromZero);
        //                            }
        //                            item.AmountGrav = AmountGrav;
        //                            item.Amount = AmountTax;
        //                            int DocNumRetIngB = 0;
        //                            foreach (enRetDocNum iret in RetDocNums)
        //                            {
        //                                if (item.TaxID == iret.TaxID)
        //                                {
        //                                    DocNumRetIngB = iret.DocNum;
        //                                    break;
        //                                }
        //                            }
        //                            if (AmountTax > 0)
        //                            {
        //                                RetIngBIndex += 1;
        //                                RetIngBrutos.Add(new cmRetPasIngBrutos()
        //                                {
        //                                    DocPto = DocPtoRetIngB,
        //                                    DocNum = DocNumRetIngB,
        //                                    Item = RetIngBIndex,
        //                                    IngBTypeID = oSupplier.IngBTypeID,
        //                                    TaxID = item.TaxID,
        //                                    Tasa = item.Tasa,
        //                                    Coeficiente = item.Coeficiente,
        //                                    Minimo = AmountMin,
        //                                    AmountPay = AmountGrav,
        //                                    AmountRet = AmountTax
        //                                });
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}
        #endregion

        #region ResetList
        public override void ResetList()
        {
            BaseResetList();
            FincResetList();
            if (Invoices != null) Invoices.Clear();
            if (AccRel != null) AccRel.Clear();
            if (ParGanancias != null) ParGanancias.Clear();
            if (RetGanancias != null) RetGanancias.Clear();
            if (ParIngBrutos != null) ParIngBrutos.Clear();
            if (RetIngBrutos != null) RetIngBrutos.Clear();
            if (RetDocNums != null) RetDocNums.Clear();
        }
        #endregion
    }
}
