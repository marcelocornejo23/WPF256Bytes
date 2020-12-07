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
    public partial class cnCrudAnmatAgentes : Wpf256.cnCRUD
    {
        public cnCrudAnmatAgentes()
        {
            EdlDRO.cmCrudAnmatAgentes def = new EdlDRO.cmCrudAnmatAgentes();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmCrudAnmatAgentes();
            _oBrl = new BrlDRO.brCrudAnmatAgentes();
            InitializeComponent();
            EdlDRO.cmCrudAnmatAgentes obj = (EdlDRO.cmCrudAnmatAgentes)_oEntContext;
        }

        public override void Debug()
        {
            EdlDRO.cmCrudAnmatAgentes obj = (EdlDRO.cmCrudAnmatAgentes)_oEntContext;
        }
    }
}

