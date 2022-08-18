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
                if (cnChild.FormID.Contains("Invoice"))
                {
                    EdlDRO.Ventas.cmRegWorkOrder obj = (EdlDRO.Ventas.cmRegWorkOrder)cnChild._oEntContext;
                    if (obj != null)
                        dtgProductsReEnt.ItemsSource = obj.ProdReEnt;
                }
                else
                {
                    if (cnChild.FormID.Contains("PDevolution"))
                    {
                        EdlDRO.Compras.cmRegDevolution obj = (EdlDRO.Compras.cmRegDevolution)cnChild._oEntContext;
                        if (obj != null)
                            dtgProductsReEnt.ItemsSource = obj.ProdReEnt;
                    }
                    else
                    {
                        if (cnChild.FormID.Contains("SDevolution"))
                        {
                            EdlDRO.Ventas.cmRegDevolution obj = (EdlDRO.Ventas.cmRegDevolution)cnChild._oEntContext;
                            if (obj != null)
                                dtgProductsReEnt.ItemsSource = obj.ProdReEnt;
                        }
                        else
                        {
                            if (cnChild.FormID.Contains("Destruction"))
                            {
                                EdlDRO.cmRegDestruction obj = (EdlDRO.cmRegDestruction)cnChild._oEntContext;
                                if (obj != null)
                                    dtgProductsReEnt.ItemsSource = obj.ProdReEnt;
                            }
                        }
                    }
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
                if (cnChild.FormID.Contains("Invoice"))
                {
                    EdlDRO.Ventas.cmRegWorkOrder obj = (EdlDRO.Ventas.cmRegWorkOrder)cnChild._oEntContext;
                    #region Packages
                    if (obj != null)
                    {
                        string Unique = obj.ProdReEnt[obj.ProdReEnt.Count - 1].Unique.ToString();
                        dtgProductsReEnt.ValidErrorMsg = "ESTE PRODUCTO NO ESTA SOLICITADO EN ESTE REGISTRO";
                        for (int i = 0; i < obj.ProdOrders.Count; i++)
                        {
                            if (Unique == obj.ProdOrders[i].UniqueID)
                            {
                                dtgProductsReEnt.ValidErrorMsg = "";
                                break;
                            }
                        }
                        if (dtgProductsReEnt.ValidErrorMsg == "")
                        {
                            dtgProductsReEnt.ValidErrorMsg = "ESTE PRODUCTO NO HA SIDO INGRESADO";
                            for (int i = 0; i < obj.Products.Count; i++)
                            {
                                if (Unique == obj.Products[i].Unique)
                                {
                                    int Quantity = obj.Products[i].Quantity;
                                    obj.Products.RemoveAt(i);
                                    dtgProductsReEnt.ValidErrorMsg = "";
                                    obj.ProdReEnt[obj.ProdReEnt.Count - 1].Quantity = Quantity;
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
                    if (cnChild.FormID.Contains("PDevolution"))
                    {
                        EdlDRO.Compras.cmRegDevolution obj = (EdlDRO.Compras.cmRegDevolution)cnChild._oEntContext;
                        #region Packages
                        if (obj != null)
                        {
                            string Unique = obj.ProdReEnt[obj.ProdReEnt.Count - 1].Unique.ToString();
                            dtgProductsReEnt.ValidErrorMsg = "ESTE PRODUCTO NO ESTA SOLICITADO EN ESTE REGISTRO";
                            for (int i = 0; i < obj.ProdSerOrders.Count; i++)
                            {
                                if (Unique == obj.ProdSerOrders[i].UniqueID)
                                {
                                    dtgProductsReEnt.ValidErrorMsg = "";
                                    break;
                                }
                            }
                            if (dtgProductsReEnt.ValidErrorMsg == "")
                            {
                                dtgProductsReEnt.ValidErrorMsg = "ESTE PRODUCTO NO HA SIDO INGRESADO";
                                for (int i = 0; i < obj.Products.Count; i++)
                                {
                                    if (Unique == obj.Products[i].Unique)
                                    {
                                        int Quantity = obj.Products[i].Quantity;
                                        obj.Products.RemoveAt(i);
                                        dtgProductsReEnt.ValidErrorMsg = "";
                                        obj.ProdReEnt[obj.ProdReEnt.Count - 1].Quantity = Quantity;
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
                        if (cnChild.FormID.Contains("SDevolution"))
                        {
                            EdlDRO.Ventas.cmRegDevolution obj = (EdlDRO.Ventas.cmRegDevolution)cnChild._oEntContext;
                            #region Packages
                            if (obj != null)
                            {
                                string Unique = obj.ProdReEnt[obj.ProdReEnt.Count - 1].Unique.ToString();
                                dtgProductsReEnt.ValidErrorMsg = "ESTE PRODUCTO NO ESTA SOLICITADO EN ESTE REGISTRO";
                                for (int i = 0; i < obj.ProdSerOrders.Count; i++)
                                {
                                    if (Unique == obj.ProdSerOrders[i].UniqueID)
                                    {
                                        dtgProductsReEnt.ValidErrorMsg = "";
                                        break;
                                    }
                                }
                                if (dtgProductsReEnt.ValidErrorMsg == "")
                                {
                                    dtgProductsReEnt.ValidErrorMsg = "ESTE PRODUCTO NO HA SIDO INGRESADO";
                                    for (int i = 0; i < obj.Products.Count; i++)
                                    {
                                        if (Unique == obj.Products[i].Unique)
                                        {
                                            int Quantity = obj.Products[i].Quantity;
                                            obj.Products.RemoveAt(i);
                                            dtgProductsReEnt.ValidErrorMsg = "";
                                            obj.ProdReEnt[obj.ProdReEnt.Count - 1].Quantity = Quantity;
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
                            if (cnChild.FormID.Contains("Destruction"))
                            {
                                EdlDRO.cmRegDestruction obj = (EdlDRO.cmRegDestruction)cnChild._oEntContext;
                                #region Packages
                                if (obj != null)
                                {
                                    string Unique = obj.ProdReEnt[obj.ProdReEnt.Count - 1].Unique.ToString();
                                    dtgProductsReEnt.ValidErrorMsg = "ESTE PRODUCTO NO ESTA SOLICITADO EN ESTE REGISTRO";
                                    for (int i = 0; i < obj.ProdOrders.Count; i++)
                                    {
                                        if (Unique == obj.ProdOrders[i].UniqueID)
                                        {
                                            dtgProductsReEnt.ValidErrorMsg = "";
                                            break;
                                        }
                                    }
                                    if (dtgProductsReEnt.ValidErrorMsg == "")
                                    {
                                        dtgProductsReEnt.ValidErrorMsg = "ESTE PRODUCTO NO HA SIDO INGRESADO";
                                        for (int i = 0; i < obj.Products.Count; i++)
                                        {
                                            if (Unique == obj.Products[i].Unique)
                                            {
                                                int Quantity = obj.Products[i].Quantity;
                                                obj.Products.RemoveAt(i);
                                                dtgProductsReEnt.ValidErrorMsg = "";
                                                obj.ProdReEnt[obj.ProdReEnt.Count - 1].Quantity = Quantity;
                                                obj.ProdReEnt[obj.ProdReEnt.Count - 1].IsLocked = true;
                                                break;
                                            }
                                        }
                                    }
                                }
                                #endregion
                            }
                        }
                    }
                }
            }
        }
        #endregion

        #region dtgProductsReEnt_DataGridColumnEdit
        private void dtgProductsReEnt_DataGridColumnEdit(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgProductReEnt obj;
            Edl256.edComboBox cbo = dtgProductsReEnt.cboEntity;
            if (cbo != null)
                obj = new EdlDRO.dgProductReEnt() { ProductID = (int)cbo.IdInt, SerialID = cbo.ValInt1, PackID = cbo.ValInt0 };
            else
                obj = (EdlDRO.dgProductReEnt)dtgProductsReEnt.Items[dtgProductsReEnt.SelectedIndex];
            SetDataGridColumnEdit(obj);
        }

        private void SetDataGridColumnEdit(EdlDRO.dgProductReEnt obj)
        {
            dtgProductsReEnt.Columns[2].IsReadOnly = obj.PackID != 0 || obj.SerialID != 0 || obj.ProductID == 0 ? true : false;
            dtgProductsReEnt.Columns[4].IsReadOnly = obj.PackID != 0 || obj.SerialID != 0 || obj.ProductID == 0 ? true : false;
            dtgProductsReEnt.Columns[5].IsReadOnly = obj.PackID != 0 || obj.SerialID != 0 || obj.ProductID == 0 ? true : false;
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgProductsReEnt, dtgProductsReEnt.SelectedIndex);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgProductsReEnt, row, 2);
            if (cell != null)
            {
                cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
                cell = Wpf256.DataGridHelper.GetCell(dtgProductsReEnt, row, 4);
                cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
                cell = Wpf256.DataGridHelper.GetCell(dtgProductsReEnt, row, 5);
                cell.IsTabStop = obj.PackID != 0 || obj.SerialID != 0 ? false : true;
            }
        }
        #endregion

    }
}
