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
            EdlDRO.cmAnmatMedicamentos def = new EdlDRO.cmAnmatMedicamentos();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmAnmatMedicamentos();
            _oBrl = new BrlDRO.brCrudAnmatMedicamentos();
            InitializeComponent();
            EdlDRO.cmAnmatMedicamentos obj = (EdlDRO.cmAnmatMedicamentos)_oEntContext;
        }

        public override void Debug()
        {
            EdlDRO.cmAnmatMedicamentos obj = (EdlDRO.cmAnmatMedicamentos)_oEntContext;
        }
    }
}

