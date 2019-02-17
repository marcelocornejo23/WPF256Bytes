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
    public partial class cnDocsPPricesList : Wpf256.cnDocs
    {
        #region Constants
        private List<EdlDRO.enPPriceListCol> ColsDef = new List<EdlDRO.enPPriceListCol>();
        private bool ReadFile;
        private int LeftColsWidth = 30 + 40 + 200 + 8;
        private int ColumnListIni = 4;
        private int ColDescOrd = 2;
        private double DescWidth = 200;
        private double FlagWidth = 8;
        private double ProdWidth = 180;
        private double PresWidth = 150;
        private double NoteWidth = 200;
        private double BarScrollWidth = 36;
        #endregion

        public cnDocsPPricesList()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocPPricesList def = new EdlDRO.Compras.cmDocPPricesList();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.TasIva = (decimal)21;
            def.DiscDrog = (decimal)31.03;
            _oEntContext = new EdlDRO.Compras.cmDocPPricesList();
            _oBrl = new BrlDRO.Compras.brDocsPPricesList();
            InitializeComponent();
            EdlDRO.Compras.cmDocPPricesList obj = (EdlDRO.Compras.cmDocPPricesList)_oEntContext;
            dtgViewL.ItemsSource = obj.Products;
            dtgViewP.ItemsSource = obj.Products;
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BrlDRO.Compras.brDocsPPricesList oBrl = new BrlDRO.Compras.brDocsPPricesList();
                oBrl.GetPricesListCols(ColsDef);
                SetGrid(ColsDef, 0);
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region GetParameters
        public override void GetParameters()
        {
            btnSearch.IsEnabled = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? true : false;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.Compras.cmDocPPricesList def = new EdlDRO.Compras.cmDocPPricesList();
                Wpf256.InpcHelper.ResetProperties(def);
                def.LabFilter = true;
                _oNewContext = def;
            }
            ucFile.IsEnabled = FormAction == Wpf256.Forms.Action.Insert ? true : false;
            ucFile.Text = "";
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            ReadFile = String.IsNullOrWhiteSpace(ucFile.Text.ToString()) || ucFile.Text.ToString() == "Archivo" ? false : true;
            //if (PListID.oEntity.ProcFile & !ReadFile)
            //{
            //    Wpf256.CustomControls.TaskDialog.ShowWarning("SE REQUIERE QUE SELECCIONE UN ARCHIVO PARA PROCESAR");
            //    return;
            //}
            EdlDRO.Compras.cmDocPPricesList obj = (EdlDRO.Compras.cmDocPPricesList)_oEntContext;
            if (obj.DocDate == new DateTime(2001, 01, 01))
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("DEBE INGRESAR LA FECHA DE VIGENCIA DE LA LISTA DE PRECIOS");
            }
            else
            {
                if (ReadFile & obj.PListID == 0 & ReadFile)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning("DEBE ESPECIFICAR EL TIPO DE LISTA QUE VA A PROCESAR");
                }
                else
                {
                    btnSearch.IsEnabled = false;
                    ucFile.IsEnabled = false;
                    LaboratoryID.IsEnabled = false;
                    DocDate.IsEnabled = false;
                    PListID.IsEnabled = false;
                    dtgViewL.GetFirstColumnEditable();
                    BrlDRO.Compras.brDocsPPricesList oBrl = new BrlDRO.Compras.brDocsPPricesList();
                    pgbProcess.Begin(40);
                    try
                    {
                        if (!ReadFile)
                        {
                            obj.CostID = obj.PListID == 0 ? 1 : obj.CostID;
                            oBrl.GetPricesListProds(obj.Products, obj.LaboratoryID, obj.CostID);
                        }
                        else
                        {
                            #region Leer Excel
                            pgbProcess.Update(10);
                            oBrl.GetPricesListExcel(obj.Products, ucFile.Text.ToString(),
                                PListID.oEntity.Cols.Where(x => x.ColNro != 0).ToList());
                            List<EdlDRO.Compras.enPricesListLab> oPricesListLab = obj.Products.Select(x => new EdlDRO.Compras.enPricesListLab
                            {
                                LaboratoryID = obj.LaboratoryID,
                                Item = x.Item,
                                LabCode = x.LabCode,
                                DisCode = x.DisCode,
                                AlfaBetaID = x.AlfaBetaID,
                                LabProduct = x.LabProduct,
                                LabDetail = x.LabDetail,
                                BarCode = x.BarCode,
                                Troquel = x.Troquel,
                                Gtin = x.Gtin,
                                Certificate = x.Certificate
                            }).ToList();
                            #endregion

                            #region Identificar Productos
                            pgbProcess.Update(20);
                            List<EdlDRO.Compras.enPricesListProd> oPricesListProd = oBrl.GetPricesListPFile(obj.CostID, oPricesListLab);
                            for (int y = 0; y < oPricesListProd.Count; y++)
                            {
                                for (int z = 0; z < obj.Products.Count; z++)
                                {
                                    if (oPricesListProd[y].Item == obj.Products[z].Item)
                                    {
                                        obj.Products[z].LabProdID = oPricesListProd[y].ProductID;
                                        obj.Products[z].ProductID = oPricesListProd[y].ProductID;
                                        obj.Products[z].ProductName = oPricesListProd[y].ProductName;
                                        obj.Products[z].Detail = oPricesListProd[y].Detail;
                                        obj.Products[z].Units = oPricesListProd[y].Units;
                                        obj.Products[z].PPriceLis = oPricesListProd[y].PriceLis;
                                        obj.Products[z].PDisc1 = oPricesListProd[y].Disc1;
                                        obj.Products[z].PDisc2 = oPricesListProd[y].Disc2;
                                        obj.Products[z].PDisc3 = oPricesListProd[y].Disc3;
                                        obj.Products[z].PDisc4 = oPricesListProd[y].Disc4;
                                        obj.Products[z].PQtyIng = oPricesListProd[y].QtyIng;
                                        obj.Products[z].PQtyPay = oPricesListProd[y].QtyPay;
                                        obj.Products[z].PPriceFix = oPricesListProd[y].PriceFix;
                                        break;
                                    }
                                }
                            }
                            obj.UpdPriceLis();
                            pgbProcess.Update(30);
                            #endregion
                        }
                    }
                    catch (Exception exCmd)
                    {
                        Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                    }
                    finally
                    {
                        oBrl = null;
                        pgbProcess.End();
                    }
                }
            }
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            EdlDRO.Compras.cmDocPPricesList obj = (EdlDRO.Compras.cmDocPPricesList)_oEntContext;
            if (obj.DocID != 0)
            {
                BrlDRO.Compras.brDocsPPricesList oBrl = new BrlDRO.Compras.brDocsPPricesList();
                try
                {
                    oBrl.GetDocPricesListProds(obj.Products, obj.DocID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region SetGrid
        private void SetGrid(List<EdlDRO.enPPriceListCol> Cols, int PListID)
        {
            #region Visualizar Columnas
            ScrollBarVisibility HorizontalScroll = ScrollBarVisibility.Hidden;
            double dtgWidth = LeftColsWidth;
            int i = 0;
            foreach (var item in dtgViewL.Columns)
            {
                string Header = item.Header.ToString().ToLower();
                if (i >= ColumnListIni)
                {
                    int ColID = i - (ColumnListIni - 1);
                    int ColNro = Cols.Where(x => x.ColID == ColID).Select(x => x.ColNro).First();
                    int ColWid = ColsDef.Where(x => x.ColID == ColID).Select(x => x.ColWid).First();
                    item.Width = ColWid;
                    if (ColNro != 0 || Header == "dis" || Header == "observaciones")
                    {
                        item.Visibility = Visibility.Visible;
                        if (!Header.Contains("datos varios"))
                            dtgWidth = dtgWidth + Convert.ToDouble(item.Width.ToString());
                        else
                            HorizontalScroll = ScrollBarVisibility.Visible;
                    }
                    else
                    {
                        item.Visibility = Visibility.Hidden;
                    }
                    if (Header == "observaciones") Cols.Where(x => x.ColID == ColID).ToList().ForEach(x => x.ColOrd = dtgViewL.Columns.Count - 4 - ColumnListIni);
                    if (Header == "iex") Cols.Where(x => x.ColID == ColID).ToList().ForEach(x => x.ColOrd = dtgViewL.Columns.Count - 3 - ColumnListIni);
                    if (Header == "dis") Cols.Where(x => x.ColID == ColID).ToList().ForEach(x => x.ColOrd = dtgViewL.Columns.Count - 2 - ColumnListIni);
                    if (Header == "datos varios 1") Cols.Where(x => x.ColID == ColID).ToList().ForEach(x => x.ColOrd = dtgViewL.Columns.Count - 1 - ColumnListIni);
                    if (Header == "datos varios 2") Cols.Where(x => x.ColID == ColID).ToList().ForEach(x => x.ColOrd = dtgViewL.Columns.Count - 0 - ColumnListIni);
                    if (Header == "publico/lista" || Header == "publico c/iva") item.Header = PListID == 0 ? "PUBLICO/LISTA" : "PUBLICO C/IVA";
                    if (Header == "costo final" || Header == "costo c/iva") item.Header = PListID == 0 ? "COSTO FINAL" : "COSTO C/IVA";
                    if (Header == "costo x unid" || Header == "unid c/iva") item.Header = PListID == 0 ? "COSTO X UNID" : "UNID C/IVA";
                }
                i++;
            }
            dtgViewL.HorizontalScrollBarVisibility = HorizontalScroll;
            #endregion

            #region Dimensionar Columnas
            dtgWidth = PListID == 0 ? dtgWidth - DescWidth - FlagWidth: dtgWidth ;
            double adjdesc = dtgViewL.Width - dtgWidth - BarScrollWidth;
            double adjnote = 0;
            if(adjdesc<0)
            {
                adjnote = adjdesc;
                adjdesc = 0;
            }
            else
            {
                if(adjdesc>200)
                {
                    adjnote = adjdesc - 200;
                    adjdesc = 200;
                }
            }
            double adjprod = adjdesc / 2;
            double adjpres = adjdesc / 2;
            EdlDRO.Compras.cmDocPPricesList obj = (EdlDRO.Compras.cmDocPPricesList)_oEntContext;
            i = 0;
            foreach (var item in dtgViewL.Columns)
            {
                string Header = item.Header.ToString().ToLower();
                if (PListID == 0)
                {
                    if (Header == "descripcion") dtgViewL.Columns[i].Visibility = Visibility.Hidden;
                    if (Header == "e") dtgViewL.Columns[i].Visibility = Visibility.Hidden;
                    if (Header == "producto") dtgViewL.Columns[i].Width = ProdWidth + adjprod;
                    if (Header == "presentacion") dtgViewL.Columns[i].Width = PresWidth + adjpres;
                }
                else
                {
                    if (Header == "descripcion")
                    {
                        dtgViewL.Columns[i].Visibility = Visibility.Visible;
                        dtgViewL.Columns[i].Width = DescWidth + adjdesc;
                    }
                    if (Header == "e") dtgViewL.Columns[i].Visibility = Visibility.Visible;
                    if (Header == "producto") dtgViewL.Columns[i].Width = ProdWidth;
                    if (Header == "presentacion") dtgViewL.Columns[i].Width = PresWidth;
                }
                if (Header == "observaciones") dtgViewL.Columns[i].Width = NoteWidth + adjnote;
                i++;
            }
            #endregion

            #region Ordenar Columnas
            var SortedList = Cols.OrderBy(x => x.ColOrd).ToList();
            for (int j = 0; j < SortedList.Count; j++)
            {
                int ColID = SortedList[j].ColID;
                int ColOrd = SortedList[j].ColOrd;
                if (ColOrd != 0)
                {
                    int k = 0;
                    foreach (var item in dtgViewL.Columns)
                    {
                        if (ColID + ColumnListIni - 1 == k)
                        {
                            item.DisplayIndex = ColOrd + ColumnListIni - 1;
                        }
                        k++;
                    }
                }
            }
            #endregion
        }
        #endregion

        #region GetEntity
        private void LaboratoryID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmDocPPricesList obj = (EdlDRO.Compras.cmDocPPricesList)_oEntContext;
            if (FormAction != Wpf256.Forms.Action.Query & LaboratoryID.IsEnabled)
                obj.PListID = 0;
            PListID.UpdList(obj.LaboratoryID, true);
        }
        private void PListID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmDocPPricesList obj = (EdlDRO.Compras.cmDocPPricesList)_oEntContext;
            dtgViewL.HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;
            if (PListID.oEntity.PListID != 0)
            {
                obj.CostID = PListID.oEntity.CostID;
                SetGrid(PListID.oEntity.Cols, PListID.oEntity.PListID);
            }
            else
            {
                obj.CostID = 0;
                SetGrid(ColsDef, 0);
            }
        }
        #endregion

        #region dtgViewL_DataGridColumEdit
        private void dtgViewL_DataGridColumEdit(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                EdlDRO.Compras.dgPricesListProducts obj = (EdlDRO.Compras.dgPricesListProducts)dtgViewL.Items[dtgViewL.SelectedIndex];
                dtgViewL.Columns[ColDescOrd].IsReadOnly = false;
                EdlDRO.Compras.cmDocPPricesList objParent = (EdlDRO.Compras.cmDocPPricesList)_oEntContext;
                objParent.UpdPriceLis();
            }
        }
        #endregion

        #region dtgViewL_DataGridRowDelete
        private void dtgViewL_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlDRO.Compras.cmDocPPricesList objDoc = (EdlDRO.Compras.cmDocPPricesList)_oEntContext;
            objDoc.Products.RemoveAt(dtgViewL.SelectedIndex);
            objDoc.ItemsList();
        }
        #endregion

        #region ValidFormSave FileAttachment
        public override string ValidFormSave()
        {
            string RetVal = "";
            string ProRep = "";
            EdlDRO.Compras.cmDocPPricesList obj = (EdlDRO.Compras.cmDocPPricesList)_oEntContext;
            for (int i = 0; i < obj.Products.Count; i++)
            {
                int productid = obj.Products[i].ProductID;
                string codlis = obj.Products[i].AlfaBetaID.ToString().Trim() + "*";
                if (obj.Products[i].LabCode != null)
                    codlis = codlis + obj.Products[i].LabCode.Trim() + "*";
                if (obj.Products[i].DisCode != null)
                    codlis = codlis + obj.Products[i].DisCode.Trim() + "*";
                if (obj.Products[i].BarCode != null)
                    codlis = codlis + obj.Products[i].BarCode.Trim() + "*";
                if (obj.Products[i].Troquel != null)
                    codlis = codlis + obj.Products[i].Troquel.Trim() + "*";
                if (obj.Products[i].Gtin != null)
                    codlis = codlis + obj.Products[i].Gtin.Trim() + "*";
                if (obj.Products[i].LabProduct != null)
                    codlis = codlis + obj.Products[i].LabProduct.Trim() + "*";
                if (obj.Products[i].LabDetail != null)
                    codlis = codlis + obj.Products[i].LabDetail.Trim() + "*";
                if (obj.Products[i].DatVar1 != null)
                    codlis = codlis + obj.Products[i].DatVar1.Trim() + "*";
                for (int j = i + 1; j < obj.Products.Count; j++)
                {
                    if (obj.Products[i].ProductID != 0)
                    {
                        if (obj.Products[i].ProductID == obj.Products[j].ProductID)
                            ProRep = ProRep + Wpf256.BaseHelper.StrZero(i + 1, 3) + " " + Wpf256.BaseHelper.StrZero(j + 1, 3) + " " + obj.Products[i].ProdDesc + Environment.NewLine;
                    }
                    else
                    {
                        string codlab = obj.Products[j].AlfaBetaID.ToString().Trim() + "*";
                        if (obj.Products[j].LabCode != null)
                            codlab = codlab + obj.Products[j].LabCode.Trim() + "*";
                        if (obj.Products[j].DisCode != null)
                            codlab = codlab + obj.Products[j].DisCode.Trim() + "*";
                        if (obj.Products[j].BarCode != null)
                            codlab = codlab + obj.Products[j].BarCode.Trim() + "*";
                        if (obj.Products[j].Troquel != null)
                            codlab = codlab + obj.Products[j].Troquel.Trim() + "*";
                        if (obj.Products[j].Gtin != null)
                            codlab = codlab + obj.Products[j].Gtin.Trim() + "*";
                        if (obj.Products[j].LabProduct != null)
                            codlab = codlab + obj.Products[j].LabProduct.Trim() + "*";
                        if (obj.Products[j].LabDetail != null)
                            codlab = codlab + obj.Products[j].LabDetail.Trim() + "*";
                        if (obj.Products[j].DatVar1 != null)
                            codlab = codlab + obj.Products[j].DatVar1.Trim() + "*";
                        if (codlis == codlab)
                        {
                            ProRep = ProRep + Wpf256.BaseHelper.StrZero(i + 1, 3) + " " + Wpf256.BaseHelper.StrZero(j + 1, 3) + " " + obj.Products[i].LabProdDesc + Environment.NewLine;
                        }
                    }
                }
            }
            if (!string.IsNullOrEmpty(ProRep))
            {
                RetVal = "LOS SIGUIENTES PRODUCTOS ESTAN REPETIDOS" + Environment.NewLine + Environment.NewLine + ProRep;
            }
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                if (String.IsNullOrEmpty(RetVal))
                {
                    Wpf256.bcChildWindow ucChildWindow = Wpf256.ControlsHelper.FindParentChildWindow(this);
                    if (ucChildWindow != null)
                    {
                        ucChildWindow._oFiles.Add(new Edl256.dgFile() { FilePath = ucFile.Text.ToString() });
                    }
                }
            }
            return RetVal;
        }
        #endregion
        public override void Debug()
        {
            EdlDRO.Compras.cmDocPPricesList obj = (EdlDRO.Compras.cmDocPPricesList)_oEntContext;
        }
    }
}

