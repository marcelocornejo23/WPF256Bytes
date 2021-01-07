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
    public partial class cnCrudChecksBook : Wpf256.cnCRUD
    {
        public cnCrudChecksBook()
        {
            EdlERP.cmChecksBook def = new EdlERP.cmChecksBook();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlERP.cmChecksBook();
            _oBrl = new BrlERP.brCrudChecksBook();
            InitializeComponent();
        }
    }
}

