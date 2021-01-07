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

namespace AppWPF
{
    public partial class cnCrudPaperTypes : Wpf256.cnCRUD
    {
        public cnCrudPaperTypes()
        {
            EdlWPF.cmPaperType def = new EdlWPF.cmPaperType();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlWPF.cmPaperType();
            _oBrl = new BrlWPF.brCrudPaperTypes();
            InitializeComponent();
        }
    }
}
