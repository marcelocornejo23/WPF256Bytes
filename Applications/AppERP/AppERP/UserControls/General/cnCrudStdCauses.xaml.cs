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
    public partial class cnCrudStdCauses : Wpf256.cnCRUD
    {
        public cnCrudStdCauses()
        {
            EdlERP.cmCrudStdCause def = new EdlERP.cmCrudStdCause();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.cmCrudStdCause();
            _oBrl = new BrlERP.brCrudStdCauses();
            InitializeComponent();
            EdlERP.cmCrudStdCause obj = (EdlERP.cmCrudStdCause)_oEntContext;
            dtgStdCauseDocs.ItemsSource = obj.StdCauseDocs;
        }

        #region ItemDetails
        public override void ItemDetailNew()
        {
            EdlERP.cmCrudStdCause obj = (EdlERP.cmCrudStdCause)_oEntContext;
            BrlERP.brCrudStdCauses oBrl = new BrlERP.brCrudStdCauses();
            try
            {
                oBrl.GetStdCauseDocs(obj.StdCauseDocs, obj.StdCauseID, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            EdlERP.cmCrudStdCause obj = (EdlERP.cmCrudStdCause)_oEntContext;
            if (obj.StdCauseID!=0)
            {
                BrlERP.brCrudStdCauses oBrl = new BrlERP.brCrudStdCauses();
                try
                {
                    oBrl.GetStdCauseDocs(obj.StdCauseDocs, obj.StdCauseID, Wpf256.bcApplication._UserLog);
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