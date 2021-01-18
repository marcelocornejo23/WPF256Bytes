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

namespace AppDRO
{
    public partial class cnDocsSDevOrders : Wpf256.cnDocs
    {
        private EdlDRO.Ventas.cmDocDevOrder objDoc;
        public cnDocsSDevOrders()
        {
            _IsCnDocs = true;
            EdlDRO.Ventas.cmDocDevOrder def = new EdlDRO.Ventas.cmDocDevOrder();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.Ventas.cmDocDevOrder();
            _oBrl = new BrlDRO.brDocsAdjustmentsNeg();
            InitializeComponent();
            objDoc = (EdlDRO.Ventas.cmDocDevOrder)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            //dtgDViewP.ItemsSource = objDoc.Pgroup;
            dtgDViewL.ItemsSource = objDoc.Detail;
            //dtgDViewR.ItemsSource = objDoc.Series;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("PD");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.Ventas.cmDocDevOrder def = new EdlDRO.Ventas.cmDocDevOrder();
                Edl256.InpcHelper.ResetProperties(def);
                def.DocTyp="PD";
                def.StockID = 1;
                //def.WarehID = 11;
                //def.DocDate = DateTime.Now;
                _oNewContext = def;
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.brDocsAdjustmentsNeg oBrl = new BrlDRO.brDocsAdjustmentsNeg();
                try
                {
                    //oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    BrlDRO.brDocSeries sBrl = new BrlDRO.brDocSeries();
                    //sBrl.GetSeries(objDoc.Series, objDoc.Doc, objDoc.DocID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region SetView
        private void btnProdViewP_Click(object sender, RoutedEventArgs e)
        {
            stkViewP.Visibility = Visibility.Visible;
            stkViewL.Visibility = Visibility.Hidden;
            stkViewR.Visibility = Visibility.Hidden;
        }
        private void btnProdViewL_Click(object sender, RoutedEventArgs e)
        {
            stkViewP.Visibility = Visibility.Hidden;
            stkViewL.Visibility = Visibility.Visible;
            stkViewR.Visibility = Visibility.Hidden;
        }
        private void btnProdViewR_Click(object sender, RoutedEventArgs e)
        {
            stkViewP.Visibility = Visibility.Hidden;
            stkViewL.Visibility = Visibility.Hidden;
            stkViewR.Visibility = Visibility.Visible;
        }
        public override void SetView(Wpf256.Forms.Action Action)
        {
            stkViewI.Visibility = Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Init ? Visibility.Visible : Visibility.Hidden;
            stkViewL.Visibility = Action == Wpf256.Forms.Action.Insert || Action == Wpf256.Forms.Action.Init ? Visibility.Hidden : Visibility.Visible;
            stkViewP.Visibility = Visibility.Hidden;
            stkViewR.Visibility = Visibility.Hidden;
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {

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

        #region SetReport
        public override void SetReport(Wpf256.cnDocs FormRep)
        {
            try
            {
                Wpf256.CustomControls.TaskDialog.Show("NO ESTA IMPLEMENTADA LA IMPRESION");
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

