using System;
using System.Collections.Generic;
using System.Data;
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
using CrystalDecisions.CrystalReports.Engine;
using Edl256;
using Wpf256;

namespace AppERP
{
    public partial class cnDocsPPayments : Wpf256.cnDocs
    {
        private bool _wsAfipFElect = false;
        private int SubDiaID = 2;
        private int _IvaTasaID = 0;
        private int _CustIvaID = 0;
        private EdlERP.enParameters _Parameters = new EdlERP.enParameters();
        public cnDocsPPayments()
        {
            _IsCnDocs = true;
            _PrintAfterInsert = true;
            _PrintAfterUpdate = false;
            _PrintPreview = false;
            EdlERP.Acreedores.cmDocPayments def = new EdlERP.Acreedores.cmDocPayments();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.DocTyp = "OP";
            def.DocLet = "X";
            _oNewContext = def;
            _oEntContext = new EdlERP.Acreedores.cmDocPayments();
            _oBrl = new BrlERP.Acreedores.brDocsInvDes();
            InitializeComponent();
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
            dtgInvoices.ItemsSource = obj.Invoices;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _Parameters = (EdlERP.enParameters)oBiz.GetParameters("1OPOP");
            //_wsAfipFElect = _Parameters.wsAfipFElect;
            _IvaTasaID = bcApplication.IvaID == 1 ? _Parameters.IvaTasaID : 0;
            //_IvaTasas = _Parameters.IvaTasas;
            //_Taxes = _Parameters.Taxes;
            EdlERP.Acreedores.cmDocPayments def = new EdlERP.Acreedores.cmDocPayments();
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocLet = _Parameters.DocNums[0].DocLet;
                def.DocPto = _Parameters.DocNums[0].DocPto;
                def.DocNum = _Parameters.DocNums[0].DocNum;
                def.Doc = "OP";
                def.DocTyp = "OP";
                def.DocDate = DateTime.Now;
                def.DateEnd = DateTime.Now;
            }
            _oDefContext = def;
            _oNewContext = def;
        }
        public override void SetParameters()
        {
            try
            {
                EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
                BrlERP.Acreedores.brDocsPayments oBrl = new BrlERP.Acreedores.brDocsPayments();
                oBrl.GetDocsCash(obj.CashsBook, obj.DocTyp, Wpf256.bcApplication._UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(cmBaseINPC oEntity)
        {
            EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                btnSearch.IsEnabled = true;
                if (oSupplier.Name != null)
                {
                    obj.SupplierID = oSupplier.SupplierID;
                    obj.SupplierName = oSupplier.Name;
                    obj.AccDeuID = oSupplier.AccDeuID;
                    obj.AccDeuName = oSupplier.AccDeuName;
                    obj.AccAcrID = oSupplier.AccAcrID;
                    obj.AccAcrName = oSupplier.AccAcrName;
                    obj.Cuit = oSupplier.Cuit;
                    obj.IvaID = oSupplier.IvaID;
                    obj.Address = oSupplier.Address;
                    obj.CityName = oSupplier.CityName;
                    obj.PostalCode = oSupplier.PostalCode;
                    obj.ProvinceName = oSupplier.ProvinceName;
                    obj.IvaName = oSupplier.IvaName;
                }
            }
            InvTypeID.UpdList(obj.SupplierID, false);
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
            if (obj.DocID != 0)
            {

            }
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.cnDocs FormRep)
        {
            try
            {

            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            if (_wsAfipFElect)
            {
                try
                {
                    EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
                }
                catch (Exception ex)
                {
                    RetVal = ex.Message;
                }
            }
            return RetVal;
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
            BrlERP.Acreedores.brDocsPayments oBrl = new BrlERP.Acreedores.brDocsPayments();
            try
            {
                oBrl.GetAccountsPen(obj.Invoices, obj.SupplierID, obj.InvTypeID,
                    obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                if (obj.Invoices.Count == 0)
                    Wpf256.CustomControls.TaskDialog.Show("NO EXISTEN COMPROBANTES IMPAGOS EN ESTE PERIODO");
                else
                {
                    EntityID.SetCtrEnabled(false);
                    InvTypeID.IsEnabled = false;
                    DateIni.IsEnabled = false;
                    DateEnd.IsEnabled = false;
                    btnSearch.IsEnabled = false;
                    dtgInvoices.IsEnabled = true;
                    dtgInvoices.SelectedIndex = 0;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        public override void Debug()
        {
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)_oEntContext;
        }
    }
}

