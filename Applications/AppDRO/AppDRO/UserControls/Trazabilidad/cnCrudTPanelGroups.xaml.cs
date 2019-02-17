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
    public partial class cnCrudTPanelGroups : Wpf256.cnCRUD
    {
        public cnCrudTPanelGroups()
        {
            EdlDRO.Trazabilidad.cmPanelGroup def = new EdlDRO.Trazabilidad.cmPanelGroup();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oDefContext = def;
            _oEntContext = new EdlDRO.Trazabilidad.cmPanelGroup();
            _oBrl = new BrlDRO.Trazabilidad.brCrudPanelGroup();
            InitializeComponent();
        }
    }
}



