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
    public partial class cnCrudPaperSizes : Wpf256.cnCRUD
    {
        public cnCrudPaperSizes()
        {
            EdlWPF.cmPaperSize def = new EdlWPF.cmPaperSize();
            Edl256.InpcHelper.ResetProperties(def);
            def.Active = true;
            _oNewContext = def;
            _oEntContext = new EdlWPF.cmPaperSize();
            _oBrl = new BrlWPF.brCrudPaperSizes();
            InitializeComponent();
        }
    }
}
