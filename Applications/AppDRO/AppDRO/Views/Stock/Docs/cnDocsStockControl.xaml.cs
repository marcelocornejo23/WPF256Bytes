using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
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
    public partial class cnDocsStockControl : Wpf256.cnDocs
    {
        private EdlDRO.cmDocStockControl objDoc;
        public cnDocsStockControl()
        {
            _IsCnDocs = true;
            EdlDRO.cmDocStockControl ndf = new EdlDRO.cmDocStockControl();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.StockID = 1;
            ndf.WarehID = 5;
            ndf.DocDate = DateTime.Now;
            _oNewContext = ndf;
            EdlDRO.cmDocStockControl def = new EdlDRO.cmDocStockControl();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.cmDocStockControl();
            _oBrl = new BrlDRO.brDocsStockControl();
            InitializeComponent();
            objDoc = (EdlDRO.cmDocStockControl)_oEntContext;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("SC");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            btnSearch.IsEnabled = FormAction == Wpf256.Forms.Action.Insert ? true : false;
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (objDoc.StockID == 0)
                Wpf256.CustomControls.TaskDialog.Show("DEBE INGRESAR EL STOCK");
            else
            {
                if(objDoc.WarehID==0)
                    Wpf256.CustomControls.TaskDialog.Show("DEBE INGRESAR EL DEPOSITO");
                else
                {
                    btnSearch.IsEnabled = false;
                    StockID.IsEnabled = false;
                    WarehID.IsEnabled = false;
                    CTempID.IsEnabled = false;
                    ProductID.IsEnabled = false;
                    BrlDRO.brDocsStockControl oBrl = new BrlDRO.brDocsStockControl();
                    try
                    {
                        oBrl.GetStockControl(objDoc, Wpf256.bcApplication._UserLog);
                        if (objDoc.StockFalt.Count == 0)
                            Wpf256.CustomControls.TaskDialog.Show("NO SE ENCONTRARON PRODUCTOS");
                    }
                    catch (Exception ex)
                    {
                        Wpf256.CustomControls.TaskDialog.ShowException(ex);
                    }
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.brDocsStockControl oBrl = new BrlDRO.brDocsStockControl();
                try
                {
                    oBrl.GetDetail(objDoc, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region SetReport
        public override void SetReport(Wpf256.cnDocs FormRep)
        {

        }
        #endregion
        public override void Debug()
        {
        }
    }
}

