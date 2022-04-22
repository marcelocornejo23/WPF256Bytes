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
    public partial class cnPackagesCus : UserControl
    {
        public cnPackagesCus()
        {
            InitializeComponent();
        }

        #region SetAgent
        public void SetAgent(int CustomerID, int AgenteID)
        {
            AgentID.UpdList(CustomerID, AgenteID, true, true);
        }
        #endregion

        #region AgentID
        private void AgentID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {

        }
        #endregion
    }
}
