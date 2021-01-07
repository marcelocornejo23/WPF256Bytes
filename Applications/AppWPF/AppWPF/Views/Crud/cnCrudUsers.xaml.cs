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
        private EdlWPF.cmUser objDat;
        public cnCrudUsers()
        {
            EdlWPF.cmUser def = new EdlWPF.cmUser();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            def.FormZoom = 100;
            _oNewContext = def;
            _oEntContext = new EdlWPF.cmUser();
            _oBrl = new BrlWPF.brCrudUsers();
            InitializeComponent();
            objDat= (EdlWPF.cmUser)_oEntContext;
        }
        public override void Debug()
        {
        }
    }
}
