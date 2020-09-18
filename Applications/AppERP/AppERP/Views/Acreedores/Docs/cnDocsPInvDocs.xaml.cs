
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
            EdlERP.Acreedores.cmDocInvDocs obj = (EdlERP.Acreedores.cmDocInvDocs)_oEntContext;
            dtgParent.ItemsSource = obj.Detail;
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
                    if (obj.SupplierID != 0)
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
            EdlERP.Acreedores.cmDocInvDocs obj = (EdlERP.Acreedores.cmDocInvDocs)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                if (oSupplier.Name != null)
                {
                    obj.SupplierID = oSupplier.SupplierID;
                    obj.SuppPayID = oSupplier.SupplierID;
                    obj.Note = oSupplier.NoteInv;
                    obj.Cai = oSupplier.Cai;
                    obj.GciaIvaM = oSupplier.GciaIvaM;
                    if (oSupplier.Cai != "")
                        obj.CaiExp = oSupplier.CaiExp;
                    else
                        obj.CaiExp = new DateTime(2001, 01, 01);
                    obj.DocLet = BrlERP.Comprobantes.ComprobanteHelper.GetDocLet(2, oSupplier.IvaID);
                }
                else
                {
                    obj.InvTypeID = 0;
                    obj.FacTypeID = 0;
                    obj.PayTypeID = 0;
                    obj.Detail.Clear();
                }
                FacTipoID.UpdList(obj.SupplierID, true, true);
                #region Impuestos
                if (obj.SupplierID != 0)
                {
                    SetTaxes(obj);
                }
                #endregion
            }
            else
            {
                if (oSupplier.Name != null)
                {
                    obj.AccDeuID = oSupplier.AccDeuID;
                    obj.AccDeuName = oSupplier.AccDeuName;
                    obj.AccAcrID = oSupplier.AccAcrID;
                    obj.AccAcrName = oSupplier.AccAcrName;
                    obj.GciaIvaM = oSupplier.GciaIvaM;
                }
                FacTipoID.UpdList(obj.SupplierID, true, false);
            }
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlERP.Acreedores.cmDocInvDocs obj = (EdlERP.Acreedores.cmDocInvDocs)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (!String.IsNullOrEmpty(FacTipoID.oEntity.AccAcrID))
                {
                    obj.AccAcrID = FacTipoID.oEntity.AccAcrID;
                    obj.AccAcrName = FacTipoID.oEntity.AccAcrName;
                    obj.AccDeuID = FacTipoID.oEntity.AccDeuID;
                    obj.AccDeuName = FacTipoID.oEntity.AccDeuName;
                    obj.GciaTypeID = FacTipoID.oEntity.GciaTypeID;

                    obj.DiscountG = FacTipoID.oEntity.DiscountG;
                    obj.PayTypeID = FacTipoID.oEntity.PayTypeID;
                    obj.PayMethID = FacTipoID.oEntity.PayMethID;
                    obj.DaysVal = FacTipoID.oEntity.DaysVal;
                    obj.DaysDue = FacTipoID.oEntity.DaysDue;
                    obj.DiscDue = FacTipoID.oEntity.DiscDue;
                    obj.DaysFin = FacTipoID.oEntity.DaysFin;
                    obj.DiscFin = FacTipoID.oEntity.DiscFin;
                    obj.DueDate = obj.RecDate.AddDays(FacTipoID.oEntity.DaysDue);
                    obj.FinDate = obj.RecDate.AddDays(FacTipoID.oEntity.DaysFin == 0 ? FacTipoID.oEntity.DaysDue : FacTipoID.oEntity.DaysFin);

                    InvTypeID.UpdList(obj.FacTypeID == 0 ? 0 : obj.SupplierID, FacTipoID.oEntity.InvTypeID, true);
                    PayTypeID.UpdList(obj.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayTypeID, true);
                    PayMethID.UpdList(obj.FacTypeID == 0 ? 0 : FacTipoID.oEntity.PayMethID, true);
                    obj.UpdEntry();
                }
            }
            else
            {
                if (String.IsNullOrEmpty(obj.FacTipoID))
                {
                    obj.FacTipoID = Edl256.Helper.StrZero(obj.FacTypeID, 3) + Edl256.Helper.StrZero(obj.FacItemID, 3);
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            EdlERP.Acreedores.cmDocInvDocs obj = (EdlERP.Acreedores.cmDocInvDocs)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlERP.brDocsEntry oBrE = new BrlERP.brDocsEntry();
                try
                {
                    oBrE.GetData(obj, SubDiaID, obj.Doc);
                    SetTaxes(obj);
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
        private void SetTaxes(EdlERP.Acreedores.cmDocInvDocs obj)
        {
            /// Solo permitira los impuestos generales (ej iva) y agregando 
            /// solo los que estan asignados en la ficha del proveedor
            _Taxes.Clear();
            BrlERP.brTaxesSupp oBiz = new BrlERP.brTaxesSupp();
            _TaxSupp = oBiz.GetList(obj.SupplierID, Wpf256.bcApplication._UserLog);
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            for (int i = 0; i < par.Taxes.Count; i++)
            {
                bool flag = par.Taxes[i].General ? true : false;
                // si gciaivam>0 es un proveedor de medicamentos entonces
                if (par.Taxes[i].TaxTypeID == 8 & obj.GciaIvaM > 0) flag = false;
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
                if (obj.TaxBook != null)
                    obj.TaxBook.Clear();
                obj.Taxes = _Taxes;
            }
            else
            {
                if (FormAction == Wpf256.Forms.Action.Update)
                {
                    if (obj.Taxes.Count == 0)
                    {
                        obj.Taxes = _Taxes;
                    }
                }
                List<EdlERP.enTaxBook> _TaxBook = new List<EdlERP.enTaxBook>();
                _TaxBook.AddRange(obj.TaxBook);
                obj.TaxBook.Clear();
                obj.TaxBook = _Taxes.Select(y => new EdlERP.enTaxBook
                {
                    TaxTypeID = y.TaxTypeID,
                    TaxID = y.TaxID,
                    Tasa = y.Tasa,
                    AccountID = y.AccountID,
                    AccountName = y.AccountName,
                    ShortName = y.ShortName
                }).ToList();
                foreach (EdlERP.enTaxBook item in obj.TaxBook)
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
                    foreach (EdlERP.enTaxBook itez in obj.TaxBook)
                    {
                        if (item.TaxID == itez.TaxID)
                        {
                            flag = true;
                            break;
                        }
                    }
                    if(!flag)
                    {
                        obj.TaxBook.Add(new EdlERP.enTaxBook(){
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
            obj.SetTaxes(false);
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            EdlERP.Acreedores.cmDocInvDocs obj = (EdlERP.Acreedores.cmDocInvDocs)_oEntContext;
            if (_AddRetVal.Length >= 12)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.Acreedores.cmDocInvDocs obj = (EdlERP.Acreedores.cmDocInvDocs)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                obj.SetTaxes(true);
                obj.UpdEntry();
            }
        }
        #endregion

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            try
            {
                EdlERP.Acreedores.cmDocInvDocs obj = (EdlERP.Acreedores.cmDocInvDocs)_oEntContext;
                BrlERP.Deudores.brAfipFElect oBrl = new BrlERP.Deudores.brAfipFElect();
                obj.CbteTipo = oBrl.GetCbteTipo(obj.FCE == null ? false : (bool)obj.FCE, obj.DocLet, obj.Doc);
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
            EdlERP.Acreedores.cmDocInvDocs obj = (EdlERP.Acreedores.cmDocInvDocs)_oEntContext;
        }
    }
}

