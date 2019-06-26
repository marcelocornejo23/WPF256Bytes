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
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        private EdlDRO.enParameters _Parameters = new EdlDRO.enParameters();
        public cnDocsPDevolutions()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocDevolution def = new EdlDRO.Compras.cmDocDevolution();
            Wpf256.InpcHelper.ResetProperties(def);

            _oDefContext = def;
            _oEntContext = new EdlDRO.Compras.cmDocDevolution();
            _oBrl = new BrlDRO.Compras.brDocsDevolutions();
            InitializeComponent();
            EdlDRO.Compras.cmDocDevolution obj = (EdlDRO.Compras.cmDocDevolution)_oEntContext;
            dtgDetail.ItemsSource = obj.Detail;
            dtgDViewP.ItemsSource = obj.Pgroup;
            dtgDViewL.ItemsSource = obj.Lgroup;
            dtgDViewS.ItemsSource = obj.Series;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _Parameters = (EdlDRO.enParameters)oBiz.GetParameters("DC");
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.Compras.cmDocDevolution def = new EdlDRO.Compras.cmDocDevolution();
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocTyp = "DC";
                def.StockID = 1;
                def.DocDate = DateTime.Now;
                _oNewContext = def;
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlDRO.Compras.cmDocDevolution obj = (EdlDRO.Compras.cmDocDevolution)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlDRO.Compras.brDocsDevolutions oBrl = new BrlDRO.Compras.brDocsDevolutions();
                try
                {
                    oBrl.GetDetail(obj.Detail, obj.DocID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        public override void RunProcess_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            EdlDRO.Compras.cmDocDevolution obj = (EdlDRO.Compras.cmDocDevolution)_oEntContext;
            try
            {
                oSerial.Clear();
                BrlDRO.brDocSeries sBrl = new BrlDRO.brDocSeries();
                sBrl.GetSeries(oSerial, obj.Doc, obj.DocID, Wpf256.bcApplication._UserLog);
            }
            catch { }
        }
        public override void ItemDetailView(string View)
        {
            EdlDRO.Compras.cmDocDevolution obj = (EdlDRO.Compras.cmDocDevolution)_oEntContext;
            if (View == "S")
            {
                if (obj.DocID != 0 & obj.Series.Count == 0)
                {
                    obj.Series.AddRange(oSerial);
                }
            }
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            EdlDRO.Compras.cmDocDevolution obj = (EdlDRO.Compras.cmDocDevolution)_oEntContext;
            if (_AddRetVal.Length >= 12)
            {
                obj.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion
    }
}

