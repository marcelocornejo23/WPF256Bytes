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
    public partial class cnDocsBankStatements : Wpf256.cnDocs
    {
        private int SubDiaID = 2;
        public cnDocsBankStatements()
        {
            _IsCnDocs = true;
            EdlERP.Finanzas.cmDocBankStatements def = new EdlERP.Finanzas.cmDocBankStatements();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oNewContext = def;
            _oEntContext = new EdlERP.Finanzas.cmDocBankStatements();
            _oBrl = new BrlERP.Finanzas.brBankStatements();
            InitializeComponent();
            EdlERP.Finanzas.cmDocBankStatements obj = (EdlERP.Finanzas.cmDocBankStatements)_oEntContext;
            dtgDetail.ItemsSource = obj.BankBSumm;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _oParameters = (EdlERP.enParameters)oBiz.GetParameters("1CBCB");
            EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            EdlERP.Finanzas.cmDocBankStatements def = new EdlERP.Finanzas.cmDocBankStatements();
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocLet = par.DocNums[0].DocLet;
                def.DocPto = par.DocNums[0].DocPto;
                def.DocNum = par.DocNums[0].DocNum;
                def.DocDate = DateTime.Now;
            }
            def.DocTyp = "CB";
            def.IvaTasa = par.IvaTasa;
            def.IdcTasa = par.IdcTasa;
            def.BExpCdpID = par.BExpCdpID;
            def.BExpCdtID = par.BExpCdtID;
            def.BExpIdcID = par.BExpIdcID;
            def.AccCheID = par.AccCheID;
            def.AccCheName = par.AccCheName;
            def.AccIbaID = par.AccIbaID;
            def.AccIbaName = par.AccIbaName;
            def.ValDateMin = par.ValDateMin;
            def.ValDateMax = par.ValDateMax;
            _oDefContext = def;
            _oNewContext = def;
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                EntityID.SetCtrEnabled(false);
                btnSearch.IsEnabled = true;
                btnSetDate.IsEnabled = true;
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(cmBaseINPC oEntity)
        {
            EdlERP.cmBankAccount oBankAccount = (EdlERP.cmBankAccount)oEntity;
            EdlERP.Finanzas.cmDocBankStatements obj = (EdlERP.Finanzas.cmDocBankStatements)_oEntContext;
            obj.Entity = oBankAccount;
            if (oBankAccount.Name != null)
            {
                obj.AccDeuID = oBankAccount.AccountID;
                obj.AccDeuName = oBankAccount.AccountName;
                obj.AccPCreID = oBankAccount.AccPCreID;
                obj.AccPCreName = oBankAccount.AccPCreName;
                obj.AccPDebID = oBankAccount.AccPDebID;
                obj.AccPDebName = oBankAccount.AccPDebName;
                obj.AccPTraID = oBankAccount.AccPTraID;
                obj.AccPTraName = oBankAccount.AccPTraName;
                obj.AccPTreID = oBankAccount.AccPTreID;
                obj.AccPTreName = oBankAccount.AccPTreName;
                obj.Idc = (bool)oBankAccount.Idc;
                obj.CurrencyID = oBankAccount.CurrencyID;
                btnSearch.IsEnabled = FormAction == Wpf256.Forms.Action.Search || FormAction == Wpf256.Forms.Action.Query ? false : true;
                btnSetDate.IsEnabled = FormAction == Wpf256.Forms.Action.Search || FormAction == Wpf256.Forms.Action.Query ? false : true;
                EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
                obj.IvaTasa = par.IvaTasa;
                obj.IdcTasa = par.IdcTasa;
                obj.BExpCdpID = par.BExpCdpID;
                obj.BExpCdtID = par.BExpCdtID;
                obj.BExpIdcID = par.BExpIdcID;
                obj.AccCheID = par.AccCheID;
                obj.AccCheName = par.AccCheName;
                obj.AccIbaID = par.AccIbaID;
                obj.AccIbaName = par.AccIbaName;
                obj.ValDateMin = par.ValDateMin;
                obj.ValDateMax = par.ValDateMax;
            }
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlERP.cmBankAccount oEntity)
        {
            EdlERP.Finanzas.cmDocBankStatements obj = (EdlERP.Finanzas.cmDocBankStatements)_oEntContext;
            obj.AccDeuID = oEntity.AccountID;
            obj.AccDeuName = oEntity.AccountName;
            obj.AccPCreID = oEntity.AccPCreID;
            obj.AccPCreName = oEntity.AccPCreName;
            obj.AccPDebID = oEntity.AccPDebID;
            obj.AccPDebName = oEntity.AccPDebName;
            obj.AccPTraID = oEntity.AccPTraID;
            obj.AccPTraName = oEntity.AccPTraName;
            obj.AccPTreID = oEntity.AccPTreID;
            obj.AccPTreName = oEntity.AccPTreName;
            obj.Idc = (bool)oEntity.Idc;
            obj.BankID = oEntity.BankID;
            obj.BankName = oEntity.Name;
            obj.CurrencyID = oEntity.CurrencyID;
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.Finanzas.cmDocBankStatements obj = (EdlERP.Finanzas.cmDocBankStatements)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlERP.Finanzas.brBankStatements oBrl = new BrlERP.Finanzas.brBankStatements();
                try
                {
                    oBrl.GetDocsBankBkDocID(obj.BankBSumm, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsCashDpDocID(obj.CashsSumm, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsExpensDocID(obj.ExpenSumm, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsCheckTDocID(obj.ChecTSumm, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsCheckPDocID(obj.ChecPSumm, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsTransFDocID(obj.TranFSumm, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsTransPDocID(obj.TranPSumm, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsTransTDocID(obj.TranTSumm, obj.DocID, Wpf256.bcApplication._UserLog);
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
                EdlERP.Finanzas.cmDocBankStatements obj = (EdlERP.Finanzas.cmDocBankStatements)_oEntContext;
                obj.SetTotal();
                if (obj.AmountSRB == 0)
                    RetVal = "NO HA INGRESADO NINGUN VALOR";
                else
                {
                    bool errordate = false;
                    foreach (EdlERP.Finanzas.dgTranTSumm item in obj.TranTSumm)
                    {
                        if (item.BankDate.Year > obj.ValDateMax.Year)
                        {
                            RetVal = "SE REGISTRARON VALORES CON FECHAS INCORRECTAS (AÑO " + item.BankDate.Year.ToString() + ")";
                            errordate = true;
                            break;
                        }
                    }
                    if (errordate)
                    {
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes(RetVal + " , DESEA CONTINUAR") == MessageBoxResult.No)
                            RetVal = "NODIALOG";
                        else RetVal = "";
                    }
                }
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
            EdlERP.Finanzas.cmDocBankStatements obj = (EdlERP.Finanzas.cmDocBankStatements)_oEntContext;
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
            EdlERP.Finanzas.cmDocBankStatements obj = (EdlERP.Finanzas.cmDocBankStatements)_oEntContext;
            BrlERP.Finanzas.brBankStatements oBrl = new BrlERP.Finanzas.brBankStatements();
            try
            {
                btnSearch.IsEnabled = false;
                EntityID.SetCtrEnabled(false);
                obj.AmountSIB = oBrl.GetAmountSIB(obj.BankID, obj.DocDate, obj.DocID, Wpf256.bcApplication._UserLog);
                oBrl.GetDocsCashDpDate(obj.CashsSumm, obj.BankID, obj.DocDate, Wpf256.bcApplication._UserLog);
                oBrl.GetDocsCheckPDate(obj.ChecPSumm, obj.BankID, obj.DocDate, Wpf256.bcApplication._UserLog);
                oBrl.GetDocsCheckTDate(obj.ChecTSumm, obj.BankID, obj.DocDate, Wpf256.bcApplication._UserLog);
                oBrl.GetDocsTransFDate(obj.TranFSumm, obj.BankID, obj.DocDate, Wpf256.bcApplication._UserLog);
                oBrl.GetDocsTransPDate(obj.TranPSumm, obj.BankID, obj.DocDate, Wpf256.bcApplication._UserLog);
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    oBrl.GetDocsExpensBankID(obj.ExpenSumm, obj.BankID, obj.DocDate, Wpf256.bcApplication._UserLog);
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region btnSetDate
        private void btnSetDate_Click(object sender, RoutedEventArgs e)
        {
            EdlERP.Finanzas.cmDocBankStatements obj = (EdlERP.Finanzas.cmDocBankStatements)_oEntContext;
            foreach (EdlERP.Finanzas.dgTranTSumm item in obj.TranTSumm)
            {
                if (item.BankDate.Year != obj.ValDateMax.Year)
                {
                    item.BankDate = new DateTime(obj.ValDateMax.Year, item.BankDate.Month, item.BankDate.Day);
                }
            }
            foreach (EdlERP.Finanzas.dgBankBSumm item in obj.BankBSumm)
            {
                if (item.BankDate.Year != obj.ValDateMax.Year & item.TypeID == 3)
                {
                    item.BankDate = new DateTime(obj.ValDateMax.Year, item.BankDate.Month, item.BankDate.Day);
                }
            }
        }
        #endregion
        public override void Debug()
        {
            EdlERP.Finanzas.cmDocBankStatements obj = (EdlERP.Finanzas.cmDocBankStatements)_oEntContext;
        }
    }
}

