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

namespace AppERP
{
    public partial class cnCrudInscGciasTypes : Wpf256.cnCRUD
    {
        public cnCrudInscGciasTypes()
        {
            EdlERP.cmInscGciasType def = new EdlERP.cmInscGciasType();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.cmInscGciasType();
            _oBrl = new BrlERP.brCrudInscGciasTypes();
            InitializeComponent();
        }
    }
}

