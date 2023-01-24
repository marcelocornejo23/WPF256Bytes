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
    public partial class cnGridSProdSerials : UserControl
    {
        public cnGridSProdSerials()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.cnChildForm cnChild = Wpf256.ControlsHelper.FindParentcnChildForm(this);
                if (cnChild != null)
                {
                    EdlDRO.cmDroDocs objDoc = (EdlDRO.cmDroDocs)cnChild.DataContext;
                    Wpf256.CustomControls.bcDataGrid dgParent = Wpf256.ControlsHelper.FindParentbcDataGrid(this);
                    EdlDRO.dgProdDocDetail obj = (EdlDRO.dgProdDocDetail)dgParent.Items[dgParent.SelectedIndex];
                    if (obj.PackID != 0)
                    {
                        switch(objDoc.DocTyp)
                        {
                            case "RV":
                                Edl256.FullObservableCollection<EdlDRO.Ventas.dgDispatchNoteDetail> oColRV = new Edl256.FullObservableCollection<EdlDRO.Ventas.dgDispatchNoteDetail>();
                                BrlDRO.Ventas.brDocsDispatchNotes oBrlRV = new BrlDRO.Ventas.brDocsDispatchNotes();
                                oBrlRV.GetDPacks(oColRV, objDoc.DocID,obj.PackID, Wpf256.bcApplication._UserLog);
                                dtgDetail.ItemsSource = oColRV;
                                break;
                            case "FV":
                                Edl256.FullObservableCollection<EdlDRO.Ventas.dgInvoiceDetail> oColFV = new Edl256.FullObservableCollection<EdlDRO.Ventas.dgInvoiceDetail>();
                                BrlDRO.Ventas.brDocsInvoices oBrlFV = new BrlDRO.Ventas.brDocsInvoices();
                                oBrlFV.GetDPacks(oColFV, objDoc.DocID, obj.PackID, Wpf256.bcApplication._UserLog);
                                dtgDetail.ItemsSource = oColFV;
                                break;
                        }
                    }
                }
            }
            catch { }
        }
    }
}
