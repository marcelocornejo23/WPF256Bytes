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
    public partial class cnDocsIncomesControl : Wpf256.cnDocs
    {
        private EdlDRO.cmDocIncomesControl objDoc;
        public cnDocsIncomesControl()
        {
            _IsCnDocs = true;
            EdlDRO.cmDocIncomesControl def = new EdlDRO.cmDocIncomesControl();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.cmDocIncomesControl();
            _oBrl = new BrlDRO.brDocsIncomesControl();
            InitializeComponent();
            objDoc = (EdlDRO.cmDocIncomesControl)_oEntContext;
            dtgDViewS.ItemsSource = objDoc.Series;
        }

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.brDocSeries sBrl = new BrlDRO.brDocSeries();
                try
                {
                    sBrl.GetSeries(objDoc.Series, objDoc.DocTyp, objDoc.DocID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

