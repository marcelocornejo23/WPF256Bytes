using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppDRO
{
    public partial class cnCrudAnmatMedicamentos : Wpf256.cnCRUD
    {
        private EdlDRO.cmCrudAnmatMedicamentos objDat;
        public cnCrudAnmatMedicamentos()
        {
            EdlDRO.cmCrudAnmatMedicamentos def = new EdlDRO.cmCrudAnmatMedicamentos();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmCrudAnmatMedicamentos();
            _oBrl = new BrlDRO.brCrudAnmatMedicamentos();
            InitializeComponent();
            objDat = (EdlDRO.cmCrudAnmatMedicamentos)_oEntContext;
            dtgMonodrogas.ItemsSource = objDat.Monodrogas;
        }

        public override void ItemDetailShow()
        {
            if (!String.IsNullOrEmpty(objDat.Gtin))
            {
                BrlDRO.brCrudAnmatMedicamentos oBrl = new BrlDRO.brCrudAnmatMedicamentos();
                try
                {
                    oBrl.GetMonodrogas(objDat.Monodrogas, objDat.Gtin, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }

        public override void Debug()
        {
        }
    }
}

