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
                def.ExpDate = DateTime.Now;
                def.RegDate = DateTime.Now;
                def.FinDate = DateTime.Now;
                def.Cai = "";
                def.CaiExp = new DateTime(2001, 01, 01);
                _oNewContext = def;
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            EdlERP.Acreedores.cmDocInvDocs obj = (EdlERP.Acreedores.cmDocInvDocs)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (oSupplier.Name != null)
                {
                    obj.SupplierID = oSupplier.SupplierID;
                    obj.SuppPayID = oSupplier.SupplierID;
                    obj.AccDeuID = oSupplier.AccDeuID;
                    obj.AccDeuName = oSupplier.AccDeuName;
                    obj.AccAcrID = oSupplier.AccAcrID;
                    obj.AccAcrName = oSupplier.AccAcrName;
                    obj.Note = oSupplier.NoteInv;
                    obj.Discount1 = oSupplier.Discount1;
                    obj.Discount2 = oSupplier.Discount2;
                    obj.DiscFinc = oSupplier.DiscFinc;
                    obj.PayTypeID = oSupplier.PayTypeID;
                    obj.DaysExp = oSupplier.DaysExp;
                    obj.DaysFin = oSupplier.DaysFin;
                    obj.ExpDate = obj.DocDate.AddDays(oSupplier.DaysExp);
                    obj.FinDate = obj.DocDate.AddDays(oSupplier.DaysFin == 0 ? oSupplier.DaysExp : oSupplier.DaysFin);
                    obj.Cai = oSupplier.Cai;
                    if (oSupplier.Cai != "")
                        obj.CaiExp = oSupplier.CaiExp;
                    else
                        obj.CaiExp = new DateTime(2001, 01, 01);
                }
                else
                {
                    obj.InvTypeID = 0;
                    obj.FacTypeID = 0;
                    obj.PayTypeID = 0;
                }
                FacTypeID.UpdList(obj.SupplierID, true, true);
                #region Impuestos
                /// Solo permitira los impuestos generales (ej iva) y agregando 
                /// solo los que estan asignados en la ficha del proveedor
                _Taxes.Clear();
                BrlERP.brTaxesSupp oBiz = new BrlERP.brTaxesSupp();
                _TaxSupp = oBiz.GetList(obj.SupplierID, Wpf256.bcApplication._UserLog);
                EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
                for (int i = 0; i < par.Taxes.Count; i++)
                {
                    bool flag = par.Taxes[i].General ? true : false;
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
                    obj.Taxes = _Taxes;
                    List<EdlERP.Acreedores.dgInvDocDetail> oDetail = obj.Taxes.Select(y => new EdlERP.Acreedores.dgInvDocDetail
                    {
                        TaxTypeID = y.TaxTypeID,
                        TaxID = y.TaxID,
                        IvaTasa = y.Tasa,
                        AccountID = y.AccountID,
                        AccountName = y.AccountName,
                        Description = y.ShortName.Trim().ToUpper() + (y.Tasa == 0 ? "" : " " + y.Tasa.ToString("N2", CultureInfo.InvariantCulture) + " %")
                    }).ToList();
                    obj.Detail.Clear();
                    obj.Detail.AddRange(oDetail);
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
                }
                FacTypeID.UpdList(obj.SupplierID, true, false);
            }
        }

        private void FacTypeID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                EdlERP.Acreedores.cmDocInvDocs obj = (EdlERP.Acreedores.cmDocInvDocs)_oEntContext;
                if (FacTypeID.oEntity.AccAcrID != null)
                {
                    obj.AccAcrID = FacTypeID.oEntity.AccAcrID != "" ? obj.AccAcrID = FacTypeID.oEntity.AccAcrID : obj.AccAcrID;
                    obj.AccAcrName = FacTypeID.oEntity.AccAcrName != "" ? obj.AccAcrName = FacTypeID.oEntity.AccAcrName : obj.AccAcrName;
                    InvTypeID.UpdList(obj.FacTypeID == 0 ? 0 : obj.SupplierID, FacTypeID.oEntity.InvTypeID, true);
                    PayTypeID.UpdList(obj.SupplierID == 0 ? 0 : obj.PayTypeID, true);
                    obj.UpdEntry();
                }
            }
        }
        #endregion

        #region  dtgParent_RowDelete
        private void dtgParent_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlERP.Acreedores.cmDocInvDocs objDoc = (EdlERP.Acreedores.cmDocInvDocs)_oEntContext;
            objDoc.Detail.RemoveAt(dtgParent.SelectedIndex);
            objDoc.ItemsList();
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            EdlERP.Acreedores.cmDocInvDocs obj = (EdlERP.Acreedores.cmDocInvDocs)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlERP.Acreedores.brDocsInvDes oBrl = new BrlERP.Acreedores.brDocsInvDes();
                try
                {
                    //oBrl.GetDetail(obj.Detail, obj.DocID, Wpf256.bcApplication._UserLog);
                    dtgParent.ItemsSource = obj.Detail;
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally { oBrl = null; }
                BrlERP.brDocsEntry oBrE = new BrlERP.brDocsEntry();
                try
                {
                    oBrE.GetData(obj, SubDiaID, obj.Doc);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally { oBrE = null; }
            }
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
                obj.SetTaxes();
                obj.UpdEntry();
            }
        }
        #endregion

        public override void Debug()
        {
            EdlERP.Acreedores.cmDocInvDocs obj = (EdlERP.Acreedores.cmDocInvDocs)_oEntContext;
        }
    }
}

