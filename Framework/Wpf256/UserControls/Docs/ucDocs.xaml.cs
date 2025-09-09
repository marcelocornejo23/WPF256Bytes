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

namespace Wpf256
{
    public partial class ucDocs : bcChildWindow
    {
        public ucDocs()
        {
            Loaded += base.ucLoaded;
            Unloaded += base.ucUnLoaded;
            InitializeComponent();
        }

        #region pgbSetWidth
        public void pgbSetWidth()
        {
            double width = this.ActualWidth - this.CreData.ActualWidth - this.UpdData.ActualWidth - 20;
            pgbProcess.Width = width < 0 ? 0 : width;
            pgbProcess.OriginalWidth = pgbProcess.Width;
        }
        #endregion
    }
}
