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
    public partial class cnCrudLPanelGroups : Wpf256.cnCRUD
    {
        public cnCrudLPanelGroups()
        {
            EdlDRO.Logistica.cmPanelGroup def = new EdlDRO.Logistica.cmPanelGroup();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            def.OrdNum = 4;
            _oNewContext = def;
            _oEntContext = new EdlDRO.Logistica.cmPanelGroup();
            _oBrl = new BrlDRO.Logistica.brCrudPanelGroup();
            InitializeComponent();
        }
    }
}



