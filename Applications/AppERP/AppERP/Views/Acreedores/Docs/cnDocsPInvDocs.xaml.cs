
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Wpf256;

namespace AppERP
{
    public partial class cnDocsPInvDocs : Wpf256.cnDocs
    {
        private EdlERP.Acreedores.cmDocInvDocs objDoc;
        private int SubDiaID = 1;
        private List<EdlERP.enTaxes> _Taxes = new List<EdlERP.enTaxes>();
        private List<EdlERP.enTaxes> _TaxSupp = new List<EdlERP.enTaxes>();
        public cnDocsPInvDocs()
        {
            _IsCnDocs = true;
            EdlERP.Acreedores.cmDocInvDocs def = new EdlERP.Acreedores.cmDocInvDocs();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Acreedores.cmDocInvDocs();
            _oBrl = new BrlERP.Acreedores.brDocsInvDes();
            InitializeComponent();
            objDoc = (EdlERP.Acreedores.cmDocInvDocs)_oEntContext;
            dtgParent.ItemsSource = objDoc.Detail;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("2FC");
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            _Taxes.Clear();
            _Taxes.AddRange(par.Taxes.ToList());
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlERP.Acreedores.cmDocInvDocs def = new EdlERP.Acreedores.cmDocInvDocs();
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocLet = bcApplication.IvaID == 1 ? "A" : "C";
                def.Doc = "FC";
                def.DueDate = DateTime.Now;
                def.RegDate = DateTime.Now;
                def.RecDate = DateTime.Now;
                def.Cai = "";
                def.CaiExp = new DateTime(2001, 01, 01);
                _oNewContext = def;
            }
            else
            {
                if(FormAction == Wpf256.Forms.Action.Update)
                {
                    EdlERP.Acreedores.cmDocInvDocs obj = (EdlERP.Acreedores.cmDocInvDocs)_oEntContext;
                    #region Impuestos
                    if (objDoc.SupplierID != 0)
                    {
                        SetTaxes(obj);
                    }
                    #endregion
                }
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                if (oSupplier.Name != null)
                {
                    objDoc.SupplierID = oSupplier.SupplierID;
                    objDoc.SuppPayID = oSupplier.SupplierID;
                    objDoc.Note = oSupplier.NoteInv;
                    objDoc.Cai = oSupplier.Cai;
                    objDoc.GciaIvaM = oSupplier.GciaIvaM;
                    if (oSupplier.Cai != "")
                        objDoc.CaiExp = oSupplier.CaiExp;
                    else
                        objDoc.CaiExp = new DateTime(2001, 01, 01);
                    objDoc.DocLet = BrlERP.Comprobantes.ComprobanteHelper.GetDocLet(2, oSupplier.IvaID);
                }
                else
                {
                    objDoc.InvTypeID = 0;
                    objDoc.FacTypeID = 0;
                    objDoc.FacItemID = 0;
                    objDoc.PayTypeID = 0;
                    objDoc.PayMethID = 0;
                    objDoc.GciaTypeID = 0;
                    objDoc.Detail.Clear();
                }
                FacTipoID.UpdList(objDoc.SupplierID, true, true);
                #region Impuestos
                if (objDoc.SupplierID != 0)
                {
                    SetTaxes(objDoc);
                }
                #endregion
            }
            else
            {
                if (oSupplier.Name != null)
                {
                    objDoc.AccDeuID = oSupplier.AccDeuID;
                    objDoc.AccDeuName = oSupplier.AccDeuName;
                    objDoc.AccAcrID = oSupplier.AccAcrID;
                    objDoc.AccAcrName = oSupplier.AccAcrName;
                    objDoc.GciaIvaM = oSupplier.GciaIvaM;
                }
                FacTipoID.UpdList(objDoc.SupplierID, true, false);
            }
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (!String.IsNullOrEmpty(FacTipoID.oEntity.AccAcrID))
                {
                    objDoc.AccAcrID = FacTipoID.oEntity.AccAcrID;
                    objDoc.AccAcrName = FacTipoID.oEntity.AccAcrName;
                    objDoc.AccDeuID = FacTipoID.oEntity.AccDeuID;
                    objDoc.AccDeuName = FacTipoID.oEntity.AccDeuName;
                    objDoc.GciaTypeID = FacTipoID.oEntity.GciaTypeID;

                    objDoc.DiscountG = FacTipoID.oEntity.DiscountG;
                    objDoc.PayTypeID = FacTipoID.oEntity.PayTypeID;
                    objDoc.PayMethID = FacTipoID.oEntity.PayMethID;
                    objDoc.DaysVal = FacTipoID.oEntity.DaysVal;
                    objDoc.DaysDue = FacTipoID.oEntity.DaysDue;
                    objDoc.DiscDue = FacTipoID.oEntity.DiscDue;
                    objDoc.DaysFin = FacTipoID.oEntity.DaysFin;
                    objDoc.DiscFin = FacTipoID.oEntity.DiscFin;
                    objDoc.DueDate = objDoc.RecDate.AddDays(FacTipoID.oEntity.DaysDue);
                    objDoc.FinDate = objDoc.RecDate.AddDays(FacTipoID.oEntity.DaysFin == 0 ? FacTipoID.oEntity.DaysDue : FacTipoID.oEntity.DaysFin);

                    InvTypeID.UpdList(objDoc.FacTypeID == 0 ? 0 : objDoc.SupplierID, FacTipoID.oEntity.InvTypeID, true);
                    PayTypeID.UpdList(objDoc.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayTypeID, true);
                    PayMethID.UpdList(objDoc.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayMethID, true);
                    objDoc.UpdEntry();
                }
            }
            else
            {
                if (String.IsNullOrEmpty(objDoc.FacTipoID))
                {
                    objDoc.FacTipoID = Edl256.Helper.StrZero(objDoc.FacTypeID, 3) + Edl256.Helper.StrZero(objDoc.FacItemID, 3);
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            if (objDoc.DocID != 0)
            {
                BrlERP.brDocsEntry oBrE = new BrlERP.brDocsEntry();
                try
                {
                    oBrE.GetData(objDoc, SubDiaID, objDoc.Doc);
                    SetTaxes(objDoc);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally { oBrE = null; }
            }
        }
        #endregion

        #region SetTaxes
        private void SetTaxes(EdlERP.Acreedores.cmDocInvDocs objDoc)
        {
            /// Solo permitira los impuestos generales (ej iva) y agregando 
            /// solo los que estan asignados en la ficha del proveedor
            _Taxes.Clear();
            BrlERP.brTaxesSupp oBiz = new BrlERP.brTaxesSupp();
            _TaxSupp = oBiz.GetList(objDoc.SupplierID, Wpf256.bcApplication._UserLog);
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            for (int i = 0; i < par.Taxes.Count; i++)
            {
                bool flag = par.Taxes[i].General ? true : false;
                // si gciaivam>0 es un proveedor de medicamentos entonces
                if (par.Taxes[i].TaxTypeID == 8 & objDoc.GciaIvaM > 0) flag = false;
                // no carga el impuesto iva facturado
                if (!flag)
                {
                    for (int j = 0; j < _TaxSupp.Count; j++)
                    {
                        if (par.Taxes[i].TaxID == _TaxSupp[j].TaxID)
                        {
                            flag = true;
                            break;
                        }
                    }
                }
                if (flag)
                {
                    _Taxes.Add(par.Taxes[i]);
                }
            }
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                if (objDoc.TaxBook != null)
                    objDoc.TaxBook.Clear();
                objDoc.Taxes = _Taxes;
            }
            else
            {
                if (FormAction == Wpf256.Forms.Action.Update)
                {
                    if (objDoc.Taxes.Count == 0)
                    {
                        objDoc.Taxes = _Taxes;
                    }
                }
                List<EdlERP.enTaxBook> _TaxBook = new List<EdlERP.enTaxBook>();
                _TaxBook.AddRange(objDoc.TaxBook);
                objDoc.TaxBook.Clear();
                objDoc.TaxBook = _Taxes.Select(y => new EdlERP.enTaxBook
                {
                    TaxTypeID = y.TaxTypeID,
                    TaxID = y.TaxID,
                    Tasa = y.Tasa,
                    AccountID = y.AccountID,
                    AccountName = y.AccountName,
                    ShortName = y.ShortName
                }).ToList();
                foreach (EdlERP.enTaxBook item in objDoc.TaxBook)
                {
                    foreach (EdlERP.enTaxBook itez in _TaxBook)
                    {
                        if (item.TaxID == itez.TaxID & item.Tasa == itez.Tasa)
                        {
                            item.AmountGrav = itez.AmountGrav;
                            item.AmountTax = itez.AmountTax;
                        }
                    }
                }
                // agrega impuestos que fueron registrados pero que actualmente en la ficha del proveedor se encuentran inactivos
                foreach (EdlERP.enTaxBook item in _TaxBook)
                {
                    bool flag = false;
                    foreach (EdlERP.enTaxBook itez in objDoc.TaxBook)
                    {
                        if (item.TaxID == itez.TaxID)
                        {
                            flag = true;
                            break;
                        }
                    }
                    if(!flag)
                    {
                        objDoc.TaxBook.Add(new EdlERP.enTaxBook(){
                           TaxTypeID=item.TaxTypeID,
                           TaxID=item.TaxID,
                           Tasa=item.Tasa,
                           AccountID=item.AccountID,
                           AccountName=item.AccountName,
                           ShortName=item.ShortName,
                           AmountGrav=item.AmountGrav,
                           AmountTax=item.AmountTax
                            });
                    }
                }
            }
            objDoc.SetTaxes(false);
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            if (_AddRetVal.Length >= 12)
            {
                objDoc.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                objDoc.SetTaxes(true);
                objDoc.UpdEntry();
            }
        }
        #endregion

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            try
            {
                BrlERP.Deudores.brAfipFElect oBrl = new BrlERP.Deudores.brAfipFElect();
                objDoc.CbteTipo = oBrl.GetCbteTipo(objDoc.FCE == null ? false : (bool)objDoc.FCE, objDoc.DocLet, objDoc.Doc);
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
            }
            return RetVal;
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

