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
        private EdlERP.Finanzas.cmDocBankStatements objDoc;
        private int SubDiaID = 2;
        public cnDocsBankStatements()
        {
            _IsCnDocs = true;
            EdlERP.Finanzas.cmDocBankStatements def = new EdlERP.Finanzas.cmDocBankStatements();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oNewContext = def;
            _oEntContext = new EdlERP.Finanzas.cmDocBankStatements();
            _oBrl = new BrlERP.Finanzas.brBankStatements();
            InitializeComponent();
            objDoc = (EdlERP.Finanzas.cmDocBankStatements)_oEntContext;
            dtgDetail.ItemsSource = objDoc.BankBSumm;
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
                Edl256.InpcHelper.ResetProperties(def);
                def.DocLet = par.DocNums[0].DocLet;
                def.DocPto = par.DocNums[0].DocPto;
                def.DocNum = par.DocNums[0].DocNum;
                def.DocDate = DateTime.Now;
            }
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
            objDoc.ValDateMin = par.ValDateMin;
            objDoc.ValDateMax = par.ValDateMax;
            if (FormAction == Wpf256.Forms.Action.Update)
            {
                EntityID.SetCtrEnabled(false);
                btnSearch.IsEnabled = true;
                btnSetDate.IsEnabled = true;
                if (objDoc.DocDate < par.ValDateMin)
                {
                    objDoc.ValDateMin = objDoc.DocDate;
                }
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(cmBaseINPC oEntity)
        {
            EdlERP.cmBankAccount oBankAccount = (EdlERP.cmBankAccount)oEntity;
            objDoc.Entity = oBankAccount;
            if (oBankAccount.Name != null)
            {
                objDoc.AccDeuID = oBankAccount.AccountID;
                objDoc.AccDeuName = oBankAccount.AccountName;
                objDoc.AccPCreID = oBankAccount.AccPCreID;
                objDoc.AccPCreName = oBankAccount.AccPCreName;
                objDoc.AccPDebID = oBankAccount.AccPDebID;
                objDoc.AccPDebName = oBankAccount.AccPDebName;
                objDoc.AccPTraID = oBankAccount.AccPTraID;
                objDoc.AccPTraName = oBankAccount.AccPTraName;
                objDoc.AccPTreID = oBankAccount.AccPTreID;
                objDoc.AccPTreName = oBankAccount.AccPTreName;
                objDoc.Idc = (bool)oBankAccount.Idc;
                objDoc.CurrencyID = oBankAccount.CurrencyID;
                btnSearch.IsEnabled = FormAction == Wpf256.Forms.Action.Search || FormAction == Wpf256.Forms.Action.Query ? false : true;
                btnSetDate.IsEnabled = FormAction == Wpf256.Forms.Action.Search || FormAction == Wpf256.Forms.Action.Query ? false : true;
                EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
                objDoc.IvaTasa = par.IvaTasa;
                objDoc.IdcTasa = par.IdcTasa;
                objDoc.BExpCdpID = par.BExpCdpID;
                objDoc.BExpCdtID = par.BExpCdtID;
                objDoc.BExpIdcID = par.BExpIdcID;
                objDoc.AccCheID = par.AccCheID;
                objDoc.AccCheName = par.AccCheName;
                objDoc.AccIbaID = par.AccIbaID;
                objDoc.AccIbaName = par.AccIbaName;
                objDoc.ValDateMin = par.ValDateMin;
                objDoc.ValDateMax = par.ValDateMax;
            }
        }
        #endregion

        #region ParEntity
        private void ParEntity(EdlERP.cmBankAccount oEntity)
        {
            objDoc.AccDeuID = oEntity.AccountID;
            objDoc.AccDeuName = oEntity.AccountName;
            objDoc.AccPCreID = oEntity.AccPCreID;
            objDoc.AccPCreName = oEntity.AccPCreName;
            objDoc.AccPDebID = oEntity.AccPDebID;
            objDoc.AccPDebName = oEntity.AccPDebName;
            objDoc.AccPTraID = oEntity.AccPTraID;
            objDoc.AccPTraName = oEntity.AccPTraName;
            objDoc.AccPTreID = oEntity.AccPTreID;
            objDoc.AccPTreName = oEntity.AccPTreName;
            objDoc.Idc = (bool)oEntity.Idc;
            objDoc.BankID = oEntity.BankID;
            objDoc.BankName = oEntity.Name;
            objDoc.CurrencyID = oEntity.CurrencyID;
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlERP.Finanzas.brBankStatements oBrl = new BrlERP.Finanzas.brBankStatements();
                try
                {
                    oBrl.GetDocsBankBkDocID(objDoc.BankBSumm, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsCashDpDocID(objDoc.CashsSumm, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsExpensDocID(objDoc.ExpenSumm, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsCheckTDocID(objDoc.ChecTSumm, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsCheckPDocID(objDoc.ChecPSumm, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsTransFDocID(objDoc.TranFSumm, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsTransPDocID(objDoc.TranPSumm, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsTransTDocID(objDoc.TranTSumm, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    objDoc.SetTotal();
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally { oBrl = null; }
                BrlERP.brDocsEntry oBrE = new BrlERP.brDocsEntry();
                try
                {
                    oBrE.GetData(objDoc, SubDiaID, objDoc.DocTyp);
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
            Wpf256.CustomControls.TaskDialog.Show("NO ESTA IMPLEMENTADA LA IMPRESION");
        }
        #endregion

        #region ValidFormSave
        public override string ValidFormSave()
        {
            string RetVal = "";
            try
            {
                objDoc.SetTotal();
                if (objDoc.AmountSRB == 0)
                    RetVal = "NO HA INGRESADO NINGUN VALOR";
                else
                {
                    bool errordate = false;
                    foreach (EdlERP.Finanzas.dgTranTSumm item in objDoc.TranTSumm)
                    {
                        if (item.BankDate > objDoc.ValDateMax || item.BankDate < objDoc.ValDateMin)
                        {
                            RetVal = "SE REGISTRARON VALORES CON FECHAS INCORRECTAS (" + item.BankDate.ToShortDateString() + ")";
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
            if (_AddRetVal.Length >= 20)
            {
                objDoc.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
                objDoc.DocNum = Convert.ToInt32(_AddRetVal.Substring(12, 8));
            }
            UpdFilesAttachments(objDoc.DocID);
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            BrlERP.Finanzas.brBankStatements oBrl = new BrlERP.Finanzas.brBankStatements();
            try
            {
                btnSearch.IsEnabled = false;
                EntityID.SetCtrEnabled(false);
                objDoc.AmountSIB = oBrl.GetAmountSIB(objDoc.BankID, objDoc.DocDate, objDoc.DocID, Wpf256.bcApplication._UserLog);
                oBrl.GetDocsCashDpDate(objDoc.CashsSumm, objDoc.BankID, objDoc.DocDate, Wpf256.bcApplication._UserLog);
                oBrl.GetDocsCheckPDate(objDoc.ChecPSumm, objDoc.BankID, objDoc.DocDate, Wpf256.bcApplication._UserLog);
                oBrl.GetDocsCheckTDate(objDoc.ChecTSumm, objDoc.BankID, objDoc.DocDate, Wpf256.bcApplication._UserLog);
                oBrl.GetDocsTransFDate(objDoc.TranFSumm, objDoc.BankID, objDoc.DocDate, Wpf256.bcApplication._UserLog);
                oBrl.GetDocsTransPDate(objDoc.TranPSumm, objDoc.BankID, objDoc.DocDate, Wpf256.bcApplication._UserLog);
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    oBrl.GetDocsExpensBankID(objDoc.ExpenSumm, objDoc.BankID, objDoc.DocDate, Wpf256.bcApplication._UserLog);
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
            foreach (EdlERP.Finanzas.dgTranTSumm item in objDoc.TranTSumm)
            {
                if (item.BankDate > objDoc.ValDateMax)
                {
                    item.BankDate = new DateTime(objDoc.ValDateMax.Year, item.BankDate.Month, item.BankDate.Day);
                }
                else
                {
                    if (item.BankDate < objDoc.ValDateMin)
                    {
                        item.BankDate = new DateTime(objDoc.ValDateMin.Year, item.BankDate.Month, item.BankDate.Day);
                    }
                }
            }
            foreach (EdlERP.Finanzas.dgBankBSumm item in objDoc.BankBSumm)
            {
                if (item.BankDate > objDoc.ValDateMax)
                {
                    item.BankDate = new DateTime(objDoc.ValDateMax.Year, item.BankDate.Month, item.BankDate.Day);
                }
                else
                {
                    if (item.BankDate < objDoc.ValDateMin)
                    {
                        item.BankDate = new DateTime(objDoc.ValDateMin.Year, item.BankDate.Month, item.BankDate.Day);
                    }
                }
            }
        }
        #endregion
        public override void Debug()
        {
        }

        private void btnNeg_Click(object sender, RoutedEventArgs e)
        {
            objDoc.AmountSRB = objDoc.AmountSRB * -1;
        }
    }
}

