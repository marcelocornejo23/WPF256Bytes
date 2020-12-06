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
        public cnCrudAnmatMedicamentos()
        {
            EdlDRO.cmCrudAnmatMedicamentos def = new EdlDRO.cmCrudAnmatMedicamentos();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmCrudAnmatMedicamentos();
            _oBrl = new BrlDRO.brCrudAnmatMedicamentos();
            InitializeComponent();
            EdlDRO.cmCrudAnmatMedicamentos obj = (EdlDRO.cmCrudAnmatMedicamentos)_oEntContext;
            dtgMonodrogas.ItemsSource = obj.Monodrogas;
        }

        public override void ItemDetailShow()
        {
            EdlDRO.cmCrudAnmatMedicamentos obj = (EdlDRO.cmCrudAnmatMedicamentos)_oEntContext;
            if (!String.IsNullOrEmpty(obj.Gtin))
            {
                BrlDRO.brCrudAnmatMedicamentos oBrl = new BrlDRO.brCrudAnmatMedicamentos();
                try
                {
                    oBrl.GetMonodrogas(obj.Monodrogas, obj.Gtin, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }

        public override void Debug()
        {
            EdlDRO.cmCrudAnmatMedicamentos obj = (EdlDRO.cmCrudAnmatMedicamentos)_oEntContext;
        }
    }
}

