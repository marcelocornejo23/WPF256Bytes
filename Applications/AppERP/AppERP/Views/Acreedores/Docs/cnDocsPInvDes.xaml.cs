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
        private EdlERP.Acreedores.cmDocInvDes objDoc;
        private int SubDiaID = 1;
        private int _IvaTasaID = 0;
        private List<EdlERP.enIvaTasa> _IvaTasas = new List<EdlERP.enIvaTasa>();
        private List<EdlERP.enTaxes> _Taxes = new List<EdlERP.enTaxes>();
        private List<EdlERP.enTaxes> _TaxSupp = new List<EdlERP.enTaxes>();
        public cnDocsPInvDes()
        {
            _IsCnDocs = true;
            EdlERP.Acreedores.cmDocInvDes def = new EdlERP.Acreedores.cmDocInvDes();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.Acreedores.cmDocInvDes();
            _oBrl = new BrlERP.Acreedores.brDocsInvDes();
            InitializeComponent();
            objDoc = (EdlERP.Acreedores.cmDocInvDes)_oEntContext;
            dtgParent.ItemsSource = objDoc.Detail;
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
                Edl256.InpcHelper.ResetProperties(def);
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
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (oSupplier.Name != null)
                {
                    objDoc.SupplierID = oSupplier.SupplierID;
                    objDoc.SuppPayID = oSupplier.SupplierID;
                    objDoc.Note = oSupplier.NoteInv;
                    objDoc.Cai = oSupplier.Cai;
                    if (oSupplier.Cai != "")
                        objDoc.CaiExp = oSupplier.CaiExp;
                    else
                        objDoc.CaiExp = new DateTime(2001, 01, 01);
                }
                else
                {
                    objDoc.InvTypeID = 0;
                    objDoc.FacTypeID = 0;
                    objDoc.FacItemID = 0;
                    objDoc.PayTypeID = 0;
                    objDoc.PayMethID = 0;
                    objDoc.GciaTypeID = 0;
                }
                FacTipoID.UpdList(objDoc.SupplierID, true, true);
                #region Impuestos
                /// Solo permitira los impuestos generales (ej iva) y agregando 
                /// solo los que estan asignados en la ficha del proveedor
                _Taxes.Clear();
                BrlERP.brTaxesSupp oBiz = new BrlERP.brTaxesSupp();
                _TaxSupp = oBiz.GetList(objDoc.SupplierID, Wpf256.bcApplication._UserLog);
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
                objDoc.Taxes = _Taxes;
                objDoc.IvaTaxID = par.IvaTaxIDPur;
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

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            objDoc.Taxes = _Taxes;
            objDoc.IvaTaxID = par.IvaTaxIDPur;
            if (_IvaTasas.Count > 0)
            {
                for (int i = 0; i < objDoc.Detail.Count; i++)
                {
                    if (_IvaTasaID != 0)
                    {
                        if (objDoc.Detail[i].IvaTasaID == 0)
                            objDoc.Detail[i].IvaTasaID = _IvaTasaID;
                        objDoc.Detail[i].IvaTasa = _IvaTasas.Where(x => x.IvaTasaID == objDoc.Detail[i].IvaTasaID).Select(x => x.Tasa).Single();
                        objDoc.Detail[i].IvaTypeID = _IvaTasas.Where(x => x.IvaTasaID == objDoc.Detail[i].IvaTasaID).Select(x => x.IvaTypeID).Single();
                        objDoc.Detail[i].IvaTasaName = _IvaTasas.Where(x => x.IvaTasaID == objDoc.Detail[i].IvaTasaID).Select(x => x.Name).Single();
                    }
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
                objDoc.IvaTaxID = par.IvaTaxIDPur;
                BrlERP.Acreedores.brDocsInvDes oBrl = new BrlERP.Acreedores.brDocsInvDes();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    dtgParent.ItemsSource = objDoc.Detail;
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally { oBrl = null; }
                BrlERP.brDocsEntry oBrE = new BrlERP.brDocsEntry();
                try
                {
                    oBrE.GetData(objDoc, SubDiaID, objDoc.Doc);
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
            if (_AddRetVal.Length >= 12)
            {
                objDoc.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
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

