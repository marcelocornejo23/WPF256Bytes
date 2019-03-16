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
    public partial class cnDocsTransCash : Wpf256.cnDocs
    {
        private EdlERP.enParameters _Parameters = new EdlERP.enParameters();
        public cnDocsTransCash()
        {
            _IsCnDocs = true;
            _PrintAfterInsert = true;
            _PrintAfterUpdate = false;
            _PrintPreview = false;
            EdlERP.Finanzas.cmDocTransCash def = new EdlERP.Finanzas.cmDocTransCash();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.DocTyp = "TC";
            def.DocLet = "X";
            _oNewContext = def;
            _oEntContext = new EdlERP.Finanzas.cmDocTransCash();
            _oBrl = new BrlERP.Deudores.brDocsInvDes();
            InitializeComponent();
            EdlERP.Finanzas.cmDocTransCash obj = (EdlERP.Finanzas.cmDocTransCash)_oEntContext;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _Parameters = (EdlERP.enParameters)oBiz.GetParameters("1TCTC");
            EdlERP.Finanzas.cmDocTransCash def = new EdlERP.Finanzas.cmDocTransCash();
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocLet = _Parameters.DocNums[0].DocLet;
                def.DocPto = _Parameters.DocNums[0].DocPto;
                def.DocNum = _Parameters.DocNums[0].DocNum;
                def.DocTyp = "TC";
                def.Doc = "TC";
                def.DocDate = DateTime.Now;
                def.DateEnd = DateTime.Now;
            }
            _oDefContext = def;
            _oNewContext = def;
        }
        #endregion

        #region GetEntity
        public override void GetEntity(cmBaseINPC oEntity)
        {
            EdlERP.cmCash oCash = (EdlERP.cmCash)oEntity;
            EdlERP.Finanzas.cmDocTransCash obj = (EdlERP.Finanzas.cmDocTransCash)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                if (oCash.Name != null)
                {
                    obj.CashID = oCash.CashID;
                    obj.CashName = oCash.Name;
                    //obj.AccDeuID = oCustomer.AccDeuID;
                    //obj.AccDeuName = oCustomer.AccDeuName;
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.Finanzas.cmDocTransCash obj = (EdlERP.Finanzas.cmDocTransCash)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlERP.Finanzas.brDocsTransCash oBrl = new BrlERP.Finanzas.brDocsTransCash();
                oBrl.GetDocsChecT(obj.ChecTBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                oBrl.GetDocsChecP(obj.ChecPBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                oBrl.GetDocsTranP(obj.TranPBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                oBrl.GetDocsCashs(obj.CashsBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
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
            try
            {
                EdlERP.Finanzas.cmDocTransCash obj = (EdlERP.Finanzas.cmDocTransCash)_oEntContext;
                obj.SetTotal();
                if (obj.Amount == 0)
                    RetVal = "NO HA INGRESADO NINGUN VALOR";
            }
            catch (Exception ex)
            {
                RetVal = ex.Message;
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
            EdlERP.Finanzas.cmDocTransCash obj = (EdlERP.Finanzas.cmDocTransCash)_oEntContext;
        }
    }
}

