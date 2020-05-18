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
    public partial class cnCrudPackages : Wpf256.cnCRUD
    {
        public cnCrudPackages()
        {
            EdlDRO.cmPackage def = new EdlDRO.cmPackage();
            Wpf256.InpcHelper.ResetProperties(def);
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmPackage();
            _oBrl = new BrlDRO.brCrudBoxes();
            InitializeComponent();
        }
    }
}

