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
    public partial class cnCrudIngBrutosTypes : Wpf256.cnCRUD
    {
        public cnCrudIngBrutosTypes()
        {
            EdlERP.cmIngBrutosType def = new EdlERP.cmIngBrutosType();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.cmIngBrutosType();
            _oBrl = new BrlERP.brCrudIngBrutosTypes();
            InitializeComponent();
        }
    }
}

