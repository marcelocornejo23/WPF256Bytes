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
    public partial class cnCrudEventGroups : Wpf256.cnCRUD
    {
        public cnCrudEventGroups()
        {
            EdlDRO.cmEventGroup def = new EdlDRO.cmEventGroup();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.cmEventGroup();
            _oBrl = new BrlDRO.brCrudEventGroups();
            InitializeComponent();
        }
    }
}

