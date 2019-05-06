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
    public partial class cnDocsPaymentsVarI : Wpf256.cnDocs
    {
        private EdlERP.enParameters _Parameters = new EdlERP.enParameters();
        private int SubDiaID = 2;
        public cnDocsPaymentsVarI()
        {
            _IsCnDocs = true;
            _PrintAfterInsert = true;
            _PrintAfterUpdate = false;
            _PrintPreview = false;
            EdlERP.Finanzas.cmDocPaymentsVar def = new EdlERP.Finanzas.cmDocPaymentsVar();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oNewContext = def;
            _oEntContext = new EdlERP.Finanzas.cmDocPaymentsVar();
            _oBrl = new BrlERP.Finanzas.brDocsPaymentsVarI();
            InitializeComponent();
            EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
            dtgExpenses.ItemsSource = obj.Expenses;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlERP.brParameters oBiz = new BrlERP.brParameters();
            _Parameters = (EdlERP.enParameters)oBiz.GetParameters("1IVIV");
            EdlERP.Finanzas.cmDocPaymentsVar def = new EdlERP.Finanzas.cmDocPaymentsVar();
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocLet = _Parameters.DocNums[0].DocLet;
                def.DocPto = _Parameters.DocNums[0].DocPto;
                def.DocNum = _Parameters.DocNums[0].DocNum;
                def.DocDate = DateTime.Now;
            }
            def.DocTyp = "IV";
            def.DocLet = "X";
            _oDefContext = def;
            _oNewContext = def;
        }
        public override void SetParameters()
        {
            try
            {
                if (FormAction == Wpf256.Forms.Action.Insert)
                {
                    EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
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

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlERP.Finanzas.brDocsPaymentsVarI oBrl = new BrlERP.Finanzas.brDocsPaymentsVarI();
                try
                {
                    oBrl.GetDocsChecT(obj.ChecTBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsTranT(obj.TranTBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocsCashs(obj.CashsBook, obj.DocTyp, obj.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetExpensesDoc(obj.Expenses, obj.DocID, Wpf256.bcApplication._UserLog);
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
                EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
                obj.SetTotal();
                obj.ExpensesRaise();
                if (obj.Amount == 0)
                    RetVal = "NO HA INGRESADO NINGUN VALOR";
                else
                {
                    if (obj.Amount != obj.SumAmountExp)
                        RetVal = "LA SUMA DE LOS VALORES INGRESADOS DEBE SER IGUAL A LA SUMA DE LOS CONCEPTOS IMPUTADOS";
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
            EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
            if (_AddRetVal.Length >= 20)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
                obj.DocNum = Convert.ToInt32(_AddRetVal.Substring(12, 8));
            }
        }
        #endregion

        #region dtgExpenses_DataGridCellValue
        private void dtgExpenses_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
            obj.ExpensesRaise();
        }
        #endregion

        #region dtgExpenses_DataGridRowDelete
        private void DtgExpenses_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
            obj.Expenses.RemoveAt(dtgExpenses.SelectedIndex);
            obj.ItemsList();
        }
        #endregion

        public override void Debug()
        {
            EdlERP.Finanzas.cmDocPaymentsVar obj = (EdlERP.Finanzas.cmDocPaymentsVar)_oEntContext;
        }
    }
}

