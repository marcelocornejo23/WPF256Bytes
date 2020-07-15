using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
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

namespace AppWPF
{
    public partial class cnCrudUsers : Wpf256.cnCRUD
    {
        public cnCrudUsers()
        {
            EdlWPF.cmUser def = new EdlWPF.cmUser();
            Wpf256.InpcHelper.ResetProperties(def);
            def.Active = true;
            def.FormZoom = 100;
            _oNewContext = def;
            _oEntContext = new EdlWPF.cmUser();
            _oBrl = new BrlWPF.brCrudUsers();
            InitializeComponent();
        }
        public override void Debug()
        {
            EdlWPF.cmUser obj = (EdlWPF.cmUser)_oEntContext;
        }
    }
}
