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

namespace AppERP
{
    public partial class cnCrudAppDocs : Wpf256.cnCRUD
    {
        private EdlERP.cmCrudAppDoc objDat;
        public cnCrudAppDocs()
        {
            EdlERP.cmCrudAppDoc def = new EdlERP.cmCrudAppDoc();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.cmCrudAppDoc();
            _oBrl = new BrlERP.brCrudAppDocs();
            InitializeComponent();
            objDat = (EdlERP.cmCrudAppDoc)_oEntContext;
            dtgStdWFlows.ItemsSource = objDat.StdWFlows;
        }

        #region ItemDetails
        public override void ItemDetailShow()
        {
            if (objDat.DocTyp != "")
            {
                BrlERP.brCrudAppDocs oBrl = new BrlERP.brCrudAppDocs();
                try
                {
                    oBrl.GetAppDocWFlows(objDat.StdWFlows, objDat.DocTyp, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion
    }
}