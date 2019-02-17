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

namespace AppWPF
{
    public partial class cnCrudUserGroups : Wpf256.cnCRUD
    {
        public cnCrudUserGroups()
        {
            EdlWPF.cmCrudUserGroup def = new EdlWPF.cmCrudUserGroup();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlWPF.cmCrudUserGroup();
            _oBrl = new BrlWPF.brCrudUserGroups();
            InitializeComponent();
            EdlWPF.cmCrudUserGroup obj = (EdlWPF.cmCrudUserGroup)_oEntContext;
            dtgPrinterForms.ItemsSource = obj.PrinterForms;
        }

        #region ItemDetails
        public override void ItemDetailNew()
        {
            EdlWPF.cmCrudUserGroup obj = (EdlWPF.cmCrudUserGroup)_oEntContext;
            BrlWPF.brCrudUserGroups oBrl = new BrlWPF.brCrudUserGroups();
            try
            {
                oBrl.GetPrinterForms(obj.PrinterForms, 0, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            EdlWPF.cmCrudUserGroup obj = (EdlWPF.cmCrudUserGroup)_oEntContext;
            if (obj.UserGroupID != 0)
            {
                BrlWPF.brCrudUserGroups oBrl = new BrlWPF.brCrudUserGroups();
                try
                {
                    oBrl.GetPrinterForms(obj.PrinterForms, obj.UserGroupID, Wpf256.bcApplication._UserLog);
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
