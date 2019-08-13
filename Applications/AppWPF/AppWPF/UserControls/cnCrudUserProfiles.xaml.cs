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
    public partial class cnCrudUserProfiles : Wpf256.cnCRUD
    {
        public cnCrudUserProfiles()
        {
            EdlWPF.cmUserProfile def = new EdlWPF.cmUserProfile();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlWPF.cmUserProfile();
            _oBrl = new BrlWPF.brCrudUserProfiles();
            InitializeComponent();
        }
    }
}

