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
    public partial class cnCrudSubDialy : Wpf256.cnCRUD
    {
        public cnCrudSubDialy()
        {
            EdlERP.cmSubDialy def = new EdlERP.cmSubDialy();
            Wpf256.InpcHelper.ResetProperties(def);
            def.EntryNo = 1;
            _oNewContext = def;
            _oEntContext = new EdlERP.cmSubDialy();
            _oBrl = new BrlERP.brCrudSubDialy();
            InitializeComponent();
        }
    }
}

