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
    public partial class cnCrudPPricesList : Wpf256.cnCRUD
    {
        public cnCrudPPricesList()
        {
            EdlDRO.cmPPriceList def = new EdlDRO.cmPPriceList();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmPPriceList();
            _oBrl = new BrlDRO.brCrudPPricesList();
            InitializeComponent();
        }
    }
}

