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
    public partial class cnCrudSaleTypes : Wpf256.cnCRUD
    {
        public cnCrudSaleTypes()
        {
            EdlDRO.AlfaBeta.cmSaleType def = new EdlDRO.AlfaBeta.cmSaleType();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.AlfaBeta.cmSaleType();
            _oBrl = new BrlDRO.AlfaBeta.brCrudSaleTypes();
            InitializeComponent();
        }
    }
}

