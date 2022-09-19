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
        private EdlDRO.cmDocDestruction objDoc;
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        public cnDocsStockControl()
        {
            _IsCnDocs = true;
            EdlDRO.cmDocDestruction ndf = new EdlDRO.cmDocDestruction();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.StockID = 1;
            ndf.DocDate = DateTime.Now;
            _oNewContext = ndf;
            EdlDRO.cmDocDestruction def = new EdlDRO.cmDocDestruction();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.cmDocDestruction();
            _oBrl = new BrlDRO.brDocsDestructions();
            InitializeComponent();
            objDoc = (EdlDRO.cmDocDestruction)_oEntContext;
            //dtgDetail.ItemsSource = objDoc.Detail;
            //dtgDViewP.ItemsSource = objDoc.Pgroup;
            //dtgDViewL.ItemsSource = objDoc.Lgroup;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("DE");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            btnSearch.IsEnabled = FormAction == Wpf256.Forms.Action.Insert ? true : false;
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {

        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.brDocsDestructions oBrl = new BrlDRO.brDocsDestructions();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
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

