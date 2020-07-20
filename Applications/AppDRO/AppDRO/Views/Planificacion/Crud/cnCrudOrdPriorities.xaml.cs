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
    public partial class cnCrudOrdPriorities : Wpf256.cnCRUD
    {
        public cnCrudOrdPriorities()
        {
            EdlDRO.cmOrdPriorities def = new EdlDRO.cmOrdPriorities();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlDRO.cmOrdPriorities();
            _oBrl = new BrlDRO.brCrudOrdPriorities();
            InitializeComponent();
        }
    }
}

