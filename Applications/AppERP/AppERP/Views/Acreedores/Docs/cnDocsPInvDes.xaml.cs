using System;
using System.Collections.Generic;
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
    public partial class cnDocsPInvDes : Wpf256.cnDocs
    {
        private int SubDiaID = 1;
        private int _IvaTasaID = 0;
        private List<EdlERP.enIvaTasa> _IvaTasas = new List<EdlERP.enIvaTasa>();
        private List<EdlERP.enTaxes> _Taxes = new List<EdlERP.enTaxes>();
        private List<EdlERP.enTaxes> _TaxSupp = new List<EdlERP.enTaxes>();
        public cnDocsPInvDes()
        {
            _IsCnDocs = true;
            EdlERP.Acreedores.cmDocInvDes def = new EdlERP.Acreedores.cmDocInvDes();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Acreedores.cmDocInvDes();
            _oBrl = new BrlERP.Acreedores.brDocsInvDes();
            InitializeComponent();
            EdlERP.Acreedores.cmDocInvDes obj = (EdlERP.Acreedores.cmDocInvDes)_oEntContext;
            dtgParent.ItemsSource = obj.Detail;
            if (App.IvaID != 1)
            {
                dtgParent.Columns[2].Visibility = Visibility.Collapsed;
                dtgParent.Columns[1].Width = Convert.ToDouble(dtgParent.Columns[1].Width.ToString()) +
                    Convert.ToDouble(dtgParent.Columns[2].Width.ToString()); ;
            }
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("2FC");
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            _IvaTasaID = bcApplication.IvaID == 1 ? par.IvaTasaID : 0;
            _IvaTasas = par.IvaTasas;
            _Taxes.Clear();
            _Taxes.AddRange(par.Taxes.ToList());
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlERP.Acreedores.cmDocInvDes def = new EdlERP.Acreedores.cmDocInvDes();
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocLet = bcApplication.IvaID == 1 ? "A" : "C";
                def.IvaTaxID = par.IvaTaxIDPur;
                def.Doc = "FC";
                def.DueDate = DateTime.Now;
                def.RegDate = DateTime.Now;
                def.RecDate = DateTime.Now;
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
            EdlERP.Acreedores.cmDocInvDes obj = (EdlERP.Acreedores.cmDocInvDes)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (oSupplier.Name != null)
                {
                    obj.SupplierID = oSupplier.SupplierID;
                    obj.SuppPayID = oSupplier.SupplierID;
                    obj.Note = oSupplier.NoteInv;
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
                    obj.FacItemID = 0;
                    obj.PayTypeID = 0;
                }
                FacTipoID.UpdList(obj.SupplierID, true, true);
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
                FacTipoID.UpdList(obj.SupplierID, true, false);
            }
        }
        #endregion

        #region FacTipoID
        private void FacTipoID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlERP.Acreedores.cmDocInvDes obj = (EdlERP.Acreedores.cmDocInvDes)_oEntContext;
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

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            EdlERP.Acreedores.cmDocInvDes obj = (EdlERP.Acreedores.cmDocInvDes)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                obj.ItemsList();
            }
            obj.Taxes = _Taxes;
            if (_IvaTasas.Count > 0)
            {
                obj.IvaTaxID = par.IvaTaxIDPur;
                int Item = 0;
                for (int i = 0; i < obj.Detail.Count; i++)
                {
                    Item++;
                    obj.Detail[i].Item = Item;
                    if (_IvaTasaID != 0)
                    {
                        if (obj.Detail[i].IvaTasaID == 0)
                            obj.Detail[i].IvaTasaID = _IvaTasaID;
                        obj.Detail[i].IvaTasa = _IvaTasas.Where(x => x.IvaTasaID == obj.Detail[i].IvaTasaID).Select(x => x.Tasa).Single();
                        obj.Detail[i].IvaTypeID = _IvaTasas.Where(x => x.IvaTasaID == obj.Detail[i].IvaTasaID).Select(x => x.IvaTypeID).Single();
                        obj.Detail[i].IvaTasaName = _IvaTasas.Where(x => x.IvaTasaID == obj.Detail[i].IvaTasaID).Select(x => x.Name).Single();
                    }
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            EdlERP.Acreedores.cmDocInvDes obj = (EdlERP.Acreedores.cmDocInvDes)_oEntContext;
            if (obj.DocID != 0)
            {
                obj.IvaTaxID = par.IvaTaxIDPur;
                BrlERP.Acreedores.brDocsInvDes oBrl = new BrlERP.Acreedores.brDocsInvDes();
                try
                {
                    oBrl.GetDetail(obj.Detail, obj.DocID, Wpf256.bcApplication._UserLog);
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
            EdlERP.Acreedores.cmDocInvDes obj = (EdlERP.Acreedores.cmDocInvDes)_oEntContext;
            if (_AddRetVal.Length >= 12)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            try
            {
                EdlERP.Acreedores.cmDocInvDes obj = (EdlERP.Acreedores.cmDocInvDes)_oEntContext;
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
            EdlERP.Acreedores.cmDocInvDes obj = (EdlERP.Acreedores.cmDocInvDes)_oEntContext;
        }
    }
}

