using EdlDRO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting;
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
using Wpf256;

namespace AppDRO
{
    public partial class cnDocsTransProd : Wpf256.cnDocs
    {
        EdlDRO.cmRegProdSerial objReg;
        private bool ChkSNTInf;
        private EdlDRO.cmDocTransProd objDoc;
        private Edl256.FullObservableCollection<EdlDRO.dgDocSerie> oSerial = new Edl256.FullObservableCollection<EdlDRO.dgDocSerie>();
        public cnDocsTransProd()
        {
            _IsCnDocs = true;
            EdlDRO.cmDocTransProd ndf = new EdlDRO.cmDocTransProd();
            Edl256.InpcHelper.ResetProperties(ndf);
            ndf.StockID = 1;
            ndf.WarehID = 5;
            ndf.DocDate = DateTime.Now;
            ndf.Gln = System.Configuration.ConfigurationManager.AppSettings["EmpresaGLN"];
            ndf.Serie = "1234567";
            ndf.LabelGS1 = "(414) " + ndf.Gln + " (21) " + ndf.Serie;
            _oNewContext = ndf;
            EdlDRO.cmDocTransProd def = new EdlDRO.cmDocTransProd();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            _oEntContext = new EdlDRO.cmDocTransProd();
            _oBrl = new BrlDRO.brDocsTransProd();
            InitializeComponent();
            objDoc = (EdlDRO.cmDocTransProd)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
        }

        #region GetParameters
        public override void GetParameters()
        {
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("TR");
            EdlDRO.enParameters par = (EdlDRO.enParameters)_oParameters;
        }
        #endregion

        #region BtnProduct
        private void BtnProduct_Click(object sender, RoutedEventArgs e)
        {
            BtnProductClick();
        }
        private void BtnProductClick()
        {
            ProductName1.Visibility = ProductName1.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
            ProductID1.Visibility = ProductID1.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
            BtnProduct.ToolTip = ProductName1.Visibility == Visibility.Visible ? "BUSQUEDA POR PRODUCTO" : "BUSQUEDA POR SERIE";
        }
        #endregion

        #region ProductName1_RaisePreSearch
        private void ProductName1_RaisePreSearch(object sender, RoutedEventArgs e)
        {
            ProductName1.RetValPreSearch = false;
            objDoc.ProductName1.Replace("+", "");
            if (objDoc.ProductName1.Length < 14)
            {
                ProductName1.RetValPreSearch = true;
                objDoc.Gln = System.Configuration.ConfigurationManager.AppSettings["EmpresaGLN"];
                objDoc.Serie = "1234567";
                objDoc.LabelGS1 = "(414) " + objDoc.Gln + " (21) " + objDoc.Serie;
            }
            else
            {
                EdlDRO.enGS1Code oGS1Code = BrlDRO.brGS1Code.ChkGS1Code(objDoc.ProductName1, objDoc.GS1Separators);
                objDoc.LabelGS1 = oGS1Code.GS1Code;
                if (oGS1Code.Lectura == oGS1Code.LabelCode & oGS1Code.Serie.Length != 0)
                {
                    if (!String.IsNullOrEmpty(oGS1Code.Gtin))
                        ProductName1.RetValPreSearch = true;
                    else
                    {
                        objDoc.ProductName1 = "";
                        objDoc.Gln = oGS1Code.Gln;
                    }
                    objDoc.Serie = oGS1Code.Serie;
                    if (oGS1Code.SepUno != 0) objDoc.SepUno = oGS1Code.SepUno;
                    if (oGS1Code.SepDos != 0) objDoc.SepDos = oGS1Code.SepDos;
                    if (!String.IsNullOrEmpty(oGS1Code.Lote))
                    {
                        objDoc.Batch = oGS1Code.Lote;
                        objDoc.Gtin = oGS1Code.Gtin;
                        if (!String.IsNullOrEmpty(oGS1Code.FecVto))
                        {
                            VtoDate.IsEnabled = false;
                            try
                            {
                                int year = Edl256.Helper.ConvertToInt32("20" + oGS1Code.FecVto.Substring(0, 2));
                                int month = Edl256.Helper.ConvertToInt32(oGS1Code.FecVto.Substring(2, 2));
                                int day = Edl256.Helper.ConvertToInt32(oGS1Code.FecVto.Substring(4, 2));
                                objDoc.VtoDate = new DateTime(year, month, day);
                            }
                            catch
                            {
                                objDoc.VtoDate = new DateTime(2001, 01, 01);
                            }
                        }
                        else
                        {
                            VtoDate.IsEnabled = true;
                        }
                        if (!String.IsNullOrEmpty(oGS1Code.FecEla))
                        {
                            try
                            {
                                int year = Edl256.Helper.ConvertToInt32("20" + oGS1Code.FecEla.Substring(0, 2));
                                int month = Edl256.Helper.ConvertToInt32(oGS1Code.FecEla.Substring(2, 2));
                                int day = Edl256.Helper.ConvertToInt32(oGS1Code.FecEla.Substring(4, 2));
                                objDoc.ElaDate = new DateTime(year, month, day);
                            }
                            catch
                            {
                                objDoc.ElaDate = new DateTime(2001, 01, 01);
                            }
                        }
                    }
                    else
                    {
                        Batch.IsEnabled = true;
                    }
                }
                else
                {
                    if (oGS1Code.Serie.Length == 0)
                        Wpf256.CustomControls.TaskDialog.ShowWarning("NO SE PUDO OBTENER EL NUMERO DE SERIE");
                    else
                        Wpf256.CustomControls.TaskDialog.ShowWarning("LECTURA: " + oGS1Code.Lectura +
                            Environment.NewLine + Environment.NewLine +
                            "CODIGO: " + oGS1Code.LabelCode, "DECODIFICACION ERRONEA");
                    //Init();
                }
            }
        }
        #endregion

        #region ProductName1_RaisePostSearch
        private void ProductName1_RaisePostSearch(object sender, RoutedEventArgs e)
        {
            GetProduct();
        }
        private void GetProduct()
        {
            if (ProductName1.oProduct != null && ProductName1.oProduct.ProductID != 0)
            {
                objDoc.ProductID1 = ProductName1.oProduct.ProductID;
                objDoc.ProductName1 = ProductName1.oProduct.Name;
                objDoc.Detail1 = ProductName1.oProduct.Detail;
                objDoc.Units1 = ProductName1.oProduct.Units;
            }
            else
            {
                string LabelGS1 = objDoc.LabelGS1;
                objDoc.ProductName1 = "";
                objDoc.LabelGS1 = LabelGS1;
                objDoc.Units1 = 0;
            }
        }
        #endregion

        #region ProductName1_RaiseKeyDown
        private void ProductName1_RaiseKeyDown(object sender, RoutedEventArgs e)
        {
            if (ProductName1.InputKey == Key.Oem6 || ProductName1.InputKey == Key.OemPlus)
            {
                objDoc.GS1Separators.Add(new EdlDRO.enGS1Sep()
                {
                    Pos = objDoc.ProductName1.Length
                });
            }
        }
        #endregion

        #region ProductID1_ValueChanged
        private void ProductID1_HandlerValueChanged(object sender, RoutedEventArgs e)
        {
            if (objDoc.ProductID1 != 0)
            {
                BrlDRO.brProductsSer oBrl = new BrlDRO.brProductsSer();
                try
                {
                    ProductName1.oProduct = oBrl.GetByLabel(objDoc.ProductID1.ToString(), Wpf256.bcApplication._UserLog);
                    GetProduct();
                    BtnProductClick();
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
                }
                finally
                {
                    oBrl = null;
                }
            }
        }
        #endregion

        #region ProductName2
        private void ProductName2_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ProductName2.Visibility = ProductName2.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
            ProductID2.Visibility = ProductID2.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
            dtgProducts.ItemsSource = "";
            objDoc.ProductID2 = 0;
            objDoc.Detail2 = "";
            objDoc.Units2 = 0;
            objDoc.UnitItem = 0;
            objDoc.UnitPack = 0;
            objDoc.Serialized = false;
        }
        #endregion

        #region ProductID2_ValueChanged
        private void ProductID2_HandlerValueChanged(object sender, RoutedEventArgs e)
        {
            if (objDoc.ProductID2 != 0)
            {
                BrlDRO.brProductsSer oBrl = new BrlDRO.brProductsSer();
                try
                {
                    dtgProducts.ItemsSource = "";
                    ProductName2.oProduct = oBrl.GetByLabel(objDoc.ProductID2.ToString(), Wpf256.bcApplication._UserLog);
                    if (ProductName2.oProduct != null && ProductName2.oProduct.ProductID != 0)
                    {
                        objDoc.ProductID2 = ProductName2.oProduct.ProductID;
                        objDoc.ProductName2 = ProductName2.oProduct.Name;
                        objDoc.Detail2 = ProductName2.oProduct.Detail;
                        objDoc.Units2 = ProductName2.oProduct.Units;
                        objDoc.UnitItem = ProductName2.oProduct.UnitItem;
                        objDoc.UnitPack = ProductName2.oProduct.UnitPack;
                        objDoc.Serialized = ProductName2.oProduct.Serialized;
                        objDoc.ProdFraID = ProductName2.oProduct.ProdFraID;
                        if (objDoc.Serialized && objDoc.ProductID1 == objDoc.ProdFraID)
                        {
                            dtgProducts.ItemsSource = objDoc.Products;
                        }
                    }
                    else
                    {
                        objDoc.ProductName2 = "";
                        objDoc.Units2 = 0;
                        objDoc.UnitItem = 0;
                        objDoc.UnitPack = 0;
                        objDoc.Serialized = false;
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
                }
                finally
                {
                    oBrl = null;
                }
            }
            ProductName2.Visibility = ProductName2.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
            ProductID2.Visibility = ProductID2.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
        }
        #endregion

        #region ProductID2_LostFocus
        private void ProductID2_LostFocus(object sender, RoutedEventArgs e)
        {
            if (objDoc.ProductID2 > 0 && objDoc.ProductID1 != objDoc.ProdFraID)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("ESTE PRODUCTO NO ES UN DERIVADO DEL PRODUCTO A FRACCIONAR");
                objDoc.ProductID2 = 0;
                objDoc.ProductName2 = "";
                objDoc.Units2 = 0;
                objDoc.UnitItem = 0;
                objDoc.UnitPack = 0;
                objDoc.Serialized = false;
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.DocID != 0)
            {
                BrlDRO.brDocsTransProd oBrl = new BrlDRO.brDocsTransProd();
                try
                {
                    oBrl.GetDetail(objDoc.Detail, objDoc.DocID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region dtgDetail_RaiseValueChanged
        private void ProductID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgTransProdDetail objDet = (EdlDRO.dgTransProdDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            objDet.StockID = objDoc.StockID;
            objDet.Quantity = objDet.UnitItem;
            if (objDoc.ProductID1 == 0)
            {
                objDoc.ProductID1 = objDet.ProductID;
                objDoc.ProductName1 = objDet.ProductName;
                objDoc.Detail1 = objDet.Detail;
                objDoc.Units1 = objDet.Units;
                if (objDet.SerialID > 0 & objDoc.BatchID == 0)
                {
                    objDoc.BatchID = objDet.BatchID;
                    objDoc.Batch = objDet.Batch;
                    objDoc.VtoDate = objDet.VtoDate;
                }
            }
        }

        private void BatchID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgTransProdDetail objDet = (EdlDRO.dgTransProdDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            if (objDet.BatchID == 0)
            {
                objDet.WarehID = 0;
                objDet.WarehName = "";
                objDet.Quantity = 0;
            }
        }
        private void WarehID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgTransProdDetail objDet = (EdlDRO.dgTransProdDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            if (objDoc.BatchID == 0)
            {
                objDoc.BatchID = objDet.BatchID;
                objDoc.Batch = objDet.Batch;
                objDoc.VtoDate = objDet.VtoDate;
            }
            if (objDet.WarehID == 0)
            {
                objDet.Quantity = 0;
            }
        }
        #endregion

        #region dtgDetail_DataGridCellValue
        private void dtgDetail_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            int index = dtgDetail.SelectedIndex;
            if (objDoc.Detail[index].ProductID > 0 && objDoc.ProductID1 != objDoc.Detail[index].ProductID)
            {
                dtgDetail.ValidErrorMsg = "ESTE PRODUCTO NO COINCIDE CON EL PRODUCTO ORIGINAL";
            }
            else
            {
                if (objDoc.Detail[index].BatchID > 0 && objDoc.BatchID != objDoc.Detail[index].BatchID)
                {
                    dtgDetail.ValidErrorMsg = "ESTE PRODUCTO NO COINCIDE CON EL LOTE ORIGINAL";
                }
                else
                {
                    if (objDoc.Detail[index].WarehID > 0 && objDoc.WarehID != objDoc.Detail[index].WarehID)
                    {
                        dtgDetail.ValidErrorMsg = "ESTE PRODUCTO NO COINCIDE CON EL DEPOSITO ORIGINAL";
                    }
                }
            }
        }
        #endregion

        #region dtgDetail_DataGridCellValid
        private void dtgDetail_DataGridCellValid(object sender, RoutedEventArgs e)
        {
            if (dtgDetail.CurrentColumn != null & objDoc.Detail.Count > dtgDetail.SelectedIndex)
            {
                objDoc.Detail[dtgDetail.SelectedIndex].Validate = dtgDetail.CurrentColumn.DisplayIndex == 1 || dtgDetail.CurrentColumn.DisplayIndex == 7 ? true : false;
            }
        }
        #endregion

        #region dtgDetail_DataGridColumnEdit
        private void dtgDetail_DataGridColumnEdit(object sender, RoutedEventArgs e)
        {
            EdlDRO.dgTransProdDetail objDet;
            Edl256.edComboBox cbo = dtgDetail.cboEntity;
            if (cbo != null)
                objDet = new EdlDRO.dgTransProdDetail() { ProductID = (int)cbo.IdInt, SerialID = cbo.ValInt1, PackID = cbo.ValInt0 };
            else
                objDet = (EdlDRO.dgTransProdDetail)dtgDetail.Items[dtgDetail.SelectedIndex];
            SetDataGridColumnEdit(objDet);
        }

        private void SetDataGridColumnEdit(EdlDRO.dgTransProdDetail objDet)
        {
            dtgDetail.Columns[4].IsReadOnly = objDet.PackID != 0 || objDet.SerialID != 0 || objDet.ProductID == 0 ? true : false;
            dtgDetail.Columns[6].IsReadOnly = objDet.PackID != 0 || objDet.SerialID != 0 || objDet.ProductID == 0 ? true : false;
            dtgDetail.Columns[7].IsReadOnly = objDet.PackID != 0 || objDet.SerialID != 0 || objDet.ProductID == 0 ? true : false;
            DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgDetail, dtgDetail.SelectedIndex);
            DataGridCell cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 4);
            if (cell != null)
            {
                cell.IsTabStop = objDet.PackID != 0 || objDet.SerialID != 0 ? false : true;
                cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 6);
                cell.IsTabStop = objDet.PackID != 0 || objDet.SerialID != 0 ? false : true;
                cell = Wpf256.DataGridHelper.GetCell(dtgDetail, row, 7);
                cell.IsTabStop = objDet.PackID != 0 || objDet.SerialID != 0 ? false : true;
            }
        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            if (_AddRetVal.Length >= 12)
            {
                objDoc.DocID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
            UpdFilesAttachments(objDoc.DocID);
        }
        #endregion

        #region dtgProducts_DataGridBeginEdit
        private void dtgProducts_DataGridBeginEdit(object sender, RoutedEventArgs e)
        {
            try
            {
                EdlDRO.dgSerProduct obj = (EdlDRO.dgSerProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
                obj.ProductBatch = objDoc.Batch;
                obj.ProductSerie = objDoc.Serie;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region dtgProducts_DataGridCellValue
        private void dtgProducts_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            try
            {
                EdlDRO.dgSerProduct obj = (EdlDRO.dgSerProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
                if (!String.IsNullOrEmpty(obj.LabelCode))
                {
                    string MsgValid = BrlDRO.brGS1Code.ChkLabelCode(obj.LabelCode, objDoc.GS1Separators,
                        objDoc.Gtin, objDoc.Gln, objDoc.Batch, objDoc.GenBatch, objDoc.SNTInf, ChkSNTInf);
                    if (!String.IsNullOrEmpty(MsgValid))
                    {
                        if (MsgValid.Substring(0, 1) == "*")
                        {
                            if (Wpf256.CustomControls.TaskDialog.ShowNoYes(MsgValid.Substring(1, MsgValid.Length - 1)) == MessageBoxResult.No)
                            {
                                MsgValid = MsgValid.Substring(1, MsgValid.Length - 1);
                            }
                            else
                            {
                                MsgValid = "";
                            }
                        }
                        else
                        {
                            Wpf256.CustomControls.TaskDialog.ShowPassword(this, MsgValid);
                        }
                        ChkSNTInf = true;
                    }
                    if (String.IsNullOrEmpty(MsgValid))
                    {
                        foreach (EdlDRO.enTraceCode item in objDoc.ActSerials)
                        {
                            if (obj.TraceCode == item.TraceCode)
                            {
                                MsgValid = "ESTA SERIE YA ESTA REGISTRADA";
                                Wpf256.CustomControls.TaskDialog.ShowPassword(this, MsgValid);
                                break;
                            }
                        }
                    }
                    if (String.IsNullOrEmpty(MsgValid))
                    {
                        int i = 0;
                        foreach (EdlDRO.dgSerProduct item in objDoc.Products)
                        {
                            i++;
                            if (i != objDoc.Products.Count & obj.TraceCode == item.TraceCode)
                            {
                                MsgValid = "ESTA SERIE YA ESTA REGISTRADA EN ESTA PANTALLA";
                                Wpf256.CustomControls.TaskDialog.ShowPassword(this, MsgValid);
                                break;
                            }
                        }
                    }
                    if (String.IsNullOrEmpty(MsgValid))
                    {
                        obj.Quantity = objDoc.UnitItem;
                        objDoc.PackCount++;
                    }
                    obj.IsInvalid = String.IsNullOrEmpty(MsgValid) ? false : true;
                    obj.MsgInvalid = MsgValid;
                    obj.IsLocked = obj.IsValid;
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region dtgProducts_DataGridCellValid
        private void dtgProducts_DataGridCellValid(object sender, RoutedEventArgs e)
        {
            try
            {
                bool setpack = false;
                if (objDoc.GenPack && objDoc.UnitPack == objDoc.PackCount)
                {
                    //ProcPack();
                    setpack = true;
                }
                if (objDoc.SumQuantity * objDoc.Units1 == objDoc.SusQuantity * objDoc.Units2)
                {
                    Wpf256.CustomControls.TaskDialog.Show("SE HA SERIALIZADO COMPLETAMENTE ESTE PRODUCTO");
                    if (setpack)
                    {
                        //Init();
                        Edl256.InpcHelper.CopyObject(_oDefContext, _oEntContext);
                    }
                    else
                    {
                        dtgProducts.IsReadOnly = true;
                    }
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

