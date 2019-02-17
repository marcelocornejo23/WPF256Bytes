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
    public partial class cnCrudPrintServers : Wpf256.cnCRUD
    {
        public cnCrudPrintServers()
        {
            EdlWPF.cmPrintServer def = new EdlWPF.cmPrintServer();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlWPF.cmPrintServer();
            _oBrl = new BrlWPF.brCrudPrintServers();
            InitializeComponent();
        }
    }
}
