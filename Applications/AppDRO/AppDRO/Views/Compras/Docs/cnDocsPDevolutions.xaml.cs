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
    public partial class cnDocsPDevolutions : Wpf256.cnDocs
    {
        private EdlDRO.Compras.cmDocDevolution objDoc;
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        public cnDocsPDevolutions()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocDevolution def = new EdlDRO.Compras.cmDocDevolution();
            Edl256.InpcHelper.ResetProperties(def);

            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocDevolution();
            _oBrl = new BrlDRO.Compras.brDocsDevolutions();
            InitializeComponent();
            objDoc = (EdlDRO.Compras.cmDocDevolution)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            dtgDViewP.ItemsSource = objDoc.Pgroup;
            dtgDViewL.ItemsSource = objDoc.Lgroup;
            dtgDViewS.ItemsSource = objDoc.Series;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("DC");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.Compras.cmDocDevolution def = new EdlDRO.Compras.cmDocDevolution();
                Edl256.InpcHelper.ResetProperties(def);
                def.StockID = 1;
                def.DocDate = DateTime.Now;
                _oNewContext = def;
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.Compras.brDocsDevolutions oBrl = new BrlDRO.Compras.brDocsDevolutions();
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
        public override void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            try
            {
                oSerial.Clear();
                BrlDRO.brDocSeries sBrl = new BrlDRO.brDocSeries();
                sBrl.GetSeries(oSerial, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
            }
            catch { }
        }
        public override void ItemDetailView(string View)
        {
            if (View == "S")
            {
                if (objDoc.DocID != 0 & objDoc.Series.Count == 0)
                {
                    objDoc.Series.AddRange(oSerial);
                }
            }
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

