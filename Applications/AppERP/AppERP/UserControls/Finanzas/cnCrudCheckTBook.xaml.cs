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
    public partial class cnCrudCheckTBook : Wpf256.cnCRUD
    {
        public cnCrudCheckTBook()
        {
            EdlERP.cmCheckTBook def = new EdlERP.cmCheckTBook();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlERP.cmCheckTBook();
            _oBrl = new BrlERP.brCrudCheckTBook();
            InitializeComponent();
        }
        public override void Debug()
        {
            EdlERP.cmCheckTBook obj = (EdlERP.cmCheckTBook)_oEntContext;
        }
    }
}

