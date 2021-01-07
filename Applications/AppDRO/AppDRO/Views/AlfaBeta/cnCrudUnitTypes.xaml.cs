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
    public partial class cnCrudUnitTypes : Wpf256.cnCRUD
    {
        public cnCrudUnitTypes()
        {
            EdlDRO.AlfaBeta.cmUnitType def = new EdlDRO.AlfaBeta.cmUnitType();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.AlfaBeta.cmUnitType();
            _oBrl = new BrlDRO.AlfaBeta.brCrudUnitTypes();
            InitializeComponent();
        }
    }
}

