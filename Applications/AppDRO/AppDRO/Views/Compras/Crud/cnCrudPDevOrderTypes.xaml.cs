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
    public partial class cnCrudPDevOrderTypes : Wpf256.cnCRUD
    {
        public cnCrudPDevOrderTypes()
        {
            EdlDRO.Compras.cmDevOrderType def = new EdlDRO.Compras.cmDevOrderType();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.Compras.cmDevOrderType();
            _oBrl = new BrlDRO.Compras.brCrudDevOrderTypes();
            InitializeComponent();
        }
    }
}

