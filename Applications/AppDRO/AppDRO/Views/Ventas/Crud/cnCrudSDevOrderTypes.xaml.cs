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

namespace AppDRO
{
    public partial class cnCrudSDevOrderTypes : Wpf256.cnCRUD
    {
        public cnCrudSDevOrderTypes()
        {
            EdlDRO.Ventas.cmDevOrderType def = new EdlDRO.Ventas.cmDevOrderType();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.Ventas.cmDevOrderType();
            _oBrl = new BrlDRO.Ventas.brCrudDevOrderTypes();
            InitializeComponent();
        }
    }
}

