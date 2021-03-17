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
    public partial class ucPanelProducts : UserControl
    {
        public ucPanelProducts()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Wpf256.cnChildForm cnChild = Wpf256.ControlsHelper.FindParentcnChildForm(this);
            if (cnChild != null)
            {
                if (cnChild.FormID.Contains("Devolution"))
                {
                    EdlDRO.Compras.cmRegPDevolution obj = (EdlDRO.Compras.cmRegPDevolution)cnChild._oEntContext;
                    if (obj != null)
                        dtgProductsReEnt.ItemsSource = obj.ProdReEnt;
                }
                else
                {

                }
            }
        }
        #endregion

        #region dtgProductsReEnt
        private void dtgProductsReEnt_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            Wpf256.cnChildForm cnChild = Wpf256.ControlsHelper.FindParentcnChildForm(this);
            if (cnChild != null)
            {
                if (cnChild.FormID.Contains("Devolution"))
                {
                    EdlDRO.Compras.cmRegPDevolution obj = (EdlDRO.Compras.cmRegPDevolution)cnChild._oEntContext;
                    #region Packages
                    if (obj != null)
                    {
                        string UniqueID = obj.ProdReEnt[obj.ProdReEnt.Count - 1].UniqueID.ToString();
                        dtgProductsReEnt.ValidErrorMsg = "ESTE PRODUCTO NO ESTA SOLICITADO EN ESTE DESPACHO";
                        for (int i = 0; i < obj.ProdOrders.Count; i++)
                        {
                            if (UniqueID == obj.ProdOrders[i].UniqueID)
                            {
                                dtgProductsReEnt.ValidErrorMsg = "";
                            }
                        }
                        if (dtgProductsReEnt.ValidErrorMsg == "")
                        {
                            dtgProductsReEnt.ValidErrorMsg = "ESTE PRODUCTO NO HA SIDO INGRESADO";
                            for (int i = 0; i < obj.Products.Count; i++)
                            {
                                if (UniqueID == obj.Products[i].UniqueID)
                                {
                                    string ProductName = obj.Products[i].ProductName;
                                    obj.Products.RemoveAt(i);
                                    for (int j = 0; j < obj.Products.Count; j++)
                                    {
                                        if (UniqueID == obj.Products[j].UniqueID)
                                        {
                                            //obj.PackagesDetail[j].BoxDes -= 1;
                                            //obj.UpdateSum();
                                            break;
                                        }
                                    }
                                    dtgProductsReEnt.ValidErrorMsg = "";
                                    obj.ProdReEnt[obj.ProdReEnt.Count - 1].ProductName = ProductName;
                                    obj.ProdReEnt[obj.ProdReEnt.Count - 1].IsLocked = true;
                                    break;
                                }
                            }
                        }
                    }
                    #endregion
                }
                else
                {

                }
            }
        }
        #endregion
    }
}
