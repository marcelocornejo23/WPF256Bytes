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
    public partial class cnDocsDeposits : Wpf256.cnDocs
    {
        private EdlERP.enParameters _Parameters = new EdlERP.enParameters();
        private int SubDiaID = 2;
        public cnDocsDeposits()
        {
            _IsCnDocs = true;
            _PrintAfterInsert = true;
            _PrintAfterUpdate = false;
            _PrintPreview = false;
            EdlERP.Finanzas.cmDocDeposits def = new EdlERP.Finanzas.cmDocDeposits();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oNewContext = def;
            _oEntContext = new EdlERP.Finanzas.cmDocDeposits();
            _oBrl = new BrlERP.Finanzas.brDocsDeposits();
            InitializeComponent();
            EdlERP.Finanzas.cmDocDeposits obj = (EdlERP.Finanzas.cmDocDeposits)_oEntContext;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _Parameters = (EdlERP.enParameters)oBiz.GetParameters("1DPDP");
            EdlERP.Finanzas.cmDocDeposits def = new EdlERP.Finanzas.cmDocDeposits();
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocLet = _Parameters.DocNums[0].DocLet;
                def.DocPto = _Parameters.DocNums[0].DocPto;
                def.DocNum = _Parameters.DocNums[0].DocNum;
                def.DocDate = DateTime.Now;
                def.DateEnd = DateTime.Now;
            }
            def.DocTyp = "DP";
            def.DocLet = "X";
            _oDefContext = def;
            _oNewContext = def;
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                EdlERP.Finanzas.cmDocDeposits obj = (EdlERP.Finanzas.cmDocDeposits)_oEntContext;
                obj.DateIni = new DateTime(2001, 01, 01);
                obj.DateEnd = DateTime.Now;
                EntityID.SetCtrEnabled(false);
                btnSearch.IsEnabled = true;
            }
        }
        public override void SetParameters()
        {
            try
            {
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    EdlERP.Finanzas.cmDocDeposits obj = (EdlERP.Finanzas.cmDocDeposits)_oEntContext;
                    BrlERP.Finanzas.brFincBase oBrl = new BrlERP.Finanzas.brFincBase();
                    oBrl.GetDocsCashs(obj.CashsBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                }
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
            EdlERP.cmBankAccount oBankAccount = (EdlERP.cmBankAccount)oEntity;
            EdlERP.Finanzas.cmDocDeposits obj = (EdlERP.Finanzas.cmDocDeposits)_oEntContext;
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update || FormAction == Wpf256.Forms.Action.Query)
            {
                if (oBankAccount.Name != null)
                {
                    obj.AccDeuID = oBankAccount.AccountID;
                    obj.AccDeuName = oBankAccount.AccountName;
                    btnSearch.IsEnabled = FormAction == Wpf256.Forms.Action.Query ? false : true;
                    if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
                    {
                        obj.BankID = oBankAccount.BankID;
                        obj.BankName = oBankAccount.Name;
                        obj.CurrencyID = oBankAccount.CurrencyID;
                    }
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.Finanzas.cmDocDeposits obj = (EdlERP.Finanzas.cmDocDeposits)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlERP.Finanzas.brDocsDeposits oBrl = new BrlERP.Finanzas.brDocsDeposits();
                try
                {
                    oBrl.GetDocsChecT(obj.ChecTBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsChecP(obj.ChecPBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsCashs(obj.CashsBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    obj.SetTotal();
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally { oBrl = null; }
                BrlERP.brDocsEntry oBrE = new BrlERP.brDocsEntry();
                try
                {
                    oBrE.GetData(obj, SubDiaID, obj.DocTyp);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally
                {
                    oBrE = null;
                }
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
                EdlERP.Finanzas.cmDocDeposits obj = (EdlERP.Finanzas.cmDocDeposits)_oEntContext;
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

        #region AfterAddItem
        public override void AfterAddItem()
        {
            EdlERP.Finanzas.cmDocDeposits obj = (EdlERP.Finanzas.cmDocDeposits)_oEntContext;
            if (_AddRetVal.Length >= 20)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
                obj.DocNum = Convert.ToInt32(_AddRetVal.Substring(12, 8));
            }
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            EdlERP.Finanzas.cmDocDeposits obj = (EdlERP.Finanzas.cmDocDeposits)_oEntContext;
            BrlERP.Finanzas.brDocsDeposits oBrl = new BrlERP.Finanzas.brDocsDeposits();
            try
            {
                oBrl.GetCheckTPen(obj.ChecTBook, obj.CurrencyID,
                    obj.DateIni, obj.DateEnd, Wpf256.bcApplication._UserLog);
                EntityID.SetCtrEnabled(false);
                DateIni.IsEnabled = false;
                DateEnd.IsEnabled = false;
                btnSearch.IsEnabled = false;
                foreach (Wpf256.CustomControls.ceDataGrid dtg in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.bcDataGrid>(CheckT))
                {
                    dtg.IsReadOnly = true;
                    dtg.IsCanUserDeleteRows = true;
                    dtg.SelectedIndex = 0;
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
            EdlERP.Finanzas.cmDocDeposits obj = (EdlERP.Finanzas.cmDocDeposits)_oEntContext;
        }
    }
}

