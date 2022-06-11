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
    public partial class cnCrudLocations : Wpf256.cnCRUD
    {
        private EdlWPF.cmCrudLocation objDat;
        public cnCrudLocations()
        {
            EdlWPF.cmCrudLocation def = new EdlWPF.cmCrudLocation();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlWPF.cmCrudLocation();
            _oBrl = new BrlWPF.brCrudLocations();
            InitializeComponent();
            objDat = (EdlWPF.cmCrudLocation)_oEntContext;
            dtgPrinterForms.ItemsSource = objDat.PrinterForms;
        }

        #region ItemDetails
        public override void ItemDetailNew()
        {
            BrlWPF.brCrudLocations oBrl = new BrlWPF.brCrudLocations();
            try
            {
                oBrl.GetPrinterForms(objDat.PrinterForms, 0, Wpf256.bcApplication._UserLog);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        public override void ItemDetailShow()
        {
            if (objDat.LocationID != 0)
            {
                BrlWPF.brCrudLocations oBrl = new BrlWPF.brCrudLocations();
                try
                {
                    oBrl.GetPrinterForms(objDat.PrinterForms, objDat.LocationID, Wpf256.bcApplication._UserLog);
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
