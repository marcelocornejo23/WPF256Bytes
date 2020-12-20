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
    public partial class cnDocsSerOrders : Wpf256.cnDocs
    {
        private EdlDRO.cmDocSerOrders objDoc;
        public cnDocsSerOrders()
        {
            _IsCnDocs = true;
            EdlDRO.cmDocSerOrders def = new EdlDRO.cmDocSerOrders();
            Wpf256.InpcHelper.ResetProperties(def);

            _oDefContext = def;
            _oEntContext = new EdlDRO.cmDocSerOrders();
            _oBrl = new BrlDRO.brDocsSerOrders();
            InitializeComponent();
            objDoc = (EdlDRO.cmDocSerOrders)_oEntContext;
            dtgDViewS.ItemsSource = objDoc.Series;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("OS");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.cmDocSerOrders def = new EdlDRO.cmDocSerOrders();
                Wpf256.InpcHelper.ResetProperties(def);
                def.DocTyp = "OS";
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
                BrlDRO.brDocSeries sBrl = new BrlDRO.brDocSeries();
                try
                {
                    sBrl.GetSeries(objDoc.Series, objDoc.Doc, objDoc.DocID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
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
    }
}

