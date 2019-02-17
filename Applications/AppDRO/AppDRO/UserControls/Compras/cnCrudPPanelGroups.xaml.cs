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
    public partial class cnCrudPPanelGroups : Wpf256.cnCRUD
    {
        public cnCrudPPanelGroups()
        {
            EdlDRO.Compras.cmPanelGroup def = new EdlDRO.Compras.cmPanelGroup();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.Compras.cmPanelGroup();
            _oBrl = new BrlDRO.Compras.brCrudPanelGroup();
            InitializeComponent();
        }
    }
}



