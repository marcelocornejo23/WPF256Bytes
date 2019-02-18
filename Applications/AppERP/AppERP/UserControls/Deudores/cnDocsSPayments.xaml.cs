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
    public partial class cnDocsSPayments : Wpf256.cnDocs
    {
        private bool _wsAfipFElect = false;
        private int SubDiaID = 2;
        private int _IvaTasaID = 0;
        private int _CustIvaID = 0;
        private EdlERP.enParameters _Parameters = new EdlERP.enParameters();
        public cnDocsSPayments()
        {
            _IsCnDocs = true;
            _PrintAfterInsert = true;
            _PrintAfterUpdate = false;
            _PrintPreview = false;
            EdlERP.Deudores.cmDocPayments def = new EdlERP.Deudores.cmDocPayments();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            //def.DocLet = "X";
            //def.DocDate = DateTime.Now;
            _oNewContext = def;
            _oEntContext = new EdlERP.Deudores.cmDocPayments();
            _oBrl = new BrlERP.Deudores.brDocsInvDes();
            InitializeComponent();
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _Parameters = (EdlERP.enParameters)oBiz.GetParameters("1RERE");
            //_wsAfipFElect = _Parameters.wsAfipFElect;
            _IvaTasaID = bcApplication.IvaID == 1 ? _Parameters.IvaTasaID : 0;
            //_IvaTasas = _Parameters.IvaTasas;
            //_Taxes = _Parameters.Taxes;
            EdlERP.Deudores.cmDocPayments def = new EdlERP.Deudores.cmDocPayments();
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocLet = _Parameters.DocNums[0].DocLet;
                def.DocPto = _Parameters.DocNums[0].DocPto;
                def.DocNum = _Parameters.DocNums[0].DocNum;
                def.Doc = "RE";
                def.DocDate = DateTime.Now;
                def.PerSerEnd = DateTime.Now;
            }
            _oDefContext = def;
            _oNewContext = def;
        }
        #endregion

        #region GetEntity
        public override void GetEntity(cmBaseINPC oEntity)
        {
            EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)oEntity;
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (oCustomer.Name != null)
                {
                    obj.CustomerID = oCustomer.CustomerID;
                    obj.CustomerName = oCustomer.Name;
                    obj.AccDeuID = oCustomer.AccDeuID;
                    obj.AccDeuName = oCustomer.AccDeuName;
                    obj.AccAcrID = oCustomer.AccAcrID;
                    obj.AccAcrName = oCustomer.AccAcrName;

                    obj.Cuit = oCustomer.Cuit;
                    obj.IvaID = oCustomer.IvaID;
                    obj.Address = oCustomer.Address;
                    obj.CityName = oCustomer.CityName;
                    obj.PostalCode = oCustomer.PostalCode;
                    obj.ProvinceName = oCustomer.ProvinceName;
                    obj.IvaName = oCustomer.IvaName;
                }
                //else
                //{
                //    obj.InvTypeID = 0;
                //}
                ////FacTypeID.UpdList(obj.CustomerID, true, true);
                //BrlERP.brPercepcionesIBCust oBiz = new BrlERP.brPercepcionesIBCust();
                //List<EdlERP.dgPercepcionesIBCust> oPerIBCust = oBiz.GetList(obj.FacTypeID == 0 ? 0 : obj.CustomerID, Wpf256.bcApplication._UserLog);
                //for (int i = 0; i < _Taxes.Count; i++)
                //{
                //    if (_Taxes[i].TaxTypeID == 3)
                //        _Taxes[i].Tasa = oPerIBCust.Where(x => x.TaxID == _Taxes[i].TaxID).Select(x => x.Tasa).Single();
                //}
            }
            //else
            //{

            //}
            InvTypeID.UpdList(obj.CustomerID, false);
        }
        #endregion

        #region GetDocNum
        private void GetDocNum(EdlERP.Deudores.cmDocPayments obj, int IvaID)
        {
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                if (bcApplication.IvaID == 1)
                {
                    //if (IvaID == 1 || IvaID == 2)
                    //{
                    //    for (int i = 0; i < _Parameters.DocNums.Count; i++)
                    //    {
                    //        if (_Parameters.DocNums[i].DocLet == "A" & _Parameters.DocNums[i].Doc == obj.Doc)
                    //        {
                    //            obj.DocLet = _Parameters.DocNums[i].DocLet;
                    //            obj.Doc = _Parameters.DocNums[i].Doc;
                    //            obj.DocPto = _Parameters.DocNums[i].DocPto;
                    //            obj.DocNum = _Parameters.DocNums[i].DocNum;
                    //            obj.Cai = _Parameters.DocNums[i].Cai;
                    //            obj.CaiExp = _Parameters.DocNums[i].CaiExp;
                    //            break;
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //    for (int i = 0; i < _Parameters.DocNums.Count; i++)
                    //    {
                    //        if (_Parameters.DocNums[i].DocLet == "B" & _Parameters.DocNums[i].Doc == obj.Doc)
                    //        {
                    //            obj.DocLet = _Parameters.DocNums[i].DocLet;
                    //            obj.Doc = _Parameters.DocNums[i].Doc;
                    //            obj.DocPto = _Parameters.DocNums[i].DocPto;
                    //            obj.DocNum = _Parameters.DocNums[i].DocNum;
                    //            obj.Cai = _Parameters.DocNums[i].Cai;
                    //            obj.CaiExp = _Parameters.DocNums[i].CaiExp;
                    //            break;
                    //        }
                    //    }
                    //}
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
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
                    EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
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

        }
        #endregion

        public override void Debug()
        {
            EdlERP.Deudores.cmDocPayments obj = (EdlERP.Deudores.cmDocPayments)_oEntContext;
        }
    }
}

