using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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
    public partial class cnDocsPLabPricesList : Wpf256.cnDocs
    {
        #region Constants
        private List<EdlDRO.enPLabPriceListCol> ColsDefs = new List<EdlDRO.enPLabPriceListCol>();
        private bool ReadFile;
        private bool ProcFile;
        private int LeftColsWidth = 30 + 40 + 200 + 8;
        private int ColumnListIni = 4;
        private int ColDescOrd = 2;
        private double DescWidth = 200;
        private double FlagWidth = 8;
        private double ProdWidth = 180;
        private double PresWidth = 150;
        private double NoteWidth = 200;
        private double BarScrollWidth = 36;
        private List<Edl256.enCollectionItems> ColsHed = new List<Edl256.enCollectionItems>();
        #endregion

        private EdlDRO.Compras.cmDocPLabPricesList objDoc;

        public cnDocsPLabPricesList()
        {
            _IsCnDocs = true;
            EdlDRO.Compras.cmDocPLabPricesList def = new EdlDRO.Compras.cmDocPLabPricesList();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.TasIva = (decimal)21;
            def.DiscDrog = (decimal)31.03;
            //def.LastRecord = true;
            _oEntContext = new EdlDRO.Compras.cmDocPLabPricesList();
            _oBrl = new BrlDRO.Compras.brDocsPLabPricesList();
            InitializeComponent();
            objDoc = (EdlDRO.Compras.cmDocPLabPricesList)_oEntContext;
            dtgViewL.ItemsSource = objDoc.Products;
            dtgViewP.ItemsSource = objDoc.Products;
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                BrlDRO.Compras.brDocsPLabPricesList oBrl = new BrlDRO.Compras.brDocsPLabPricesList();
                oBrl.GetLabPricesListCols(ColsDefs);
                SetGrid(dtgViewL, false, ColsDefs, 0);
                SetGrid(dtgViewH, true, ColsDefs, 0);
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
            BrlDRO.brParameters oBiz = new BrlDRO.brParameters();
            _oParameters = (EdlDRO.enParameters)oBiz.GetParameters("LL");
            btnSearch.IsEnabled = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? true : false;
            if (FormAction == Wpf256.Forms.Action.Insert)
            {
                EdlDRO.Compras.cmDocPLabPricesList def = new EdlDRO.Compras.cmDocPLabPricesList();
                Edl256.InpcHelper.ResetProperties(def);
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
            ProcFile = LListID.oEntity.ProcFile;
            ReadFile = String.IsNullOrWhiteSpace(ucFile.Text.ToString()) || ucFile.Text.ToString() == "Archivo" ? false : true;
            //if (LListID.oEntity.ProcFile & !ReadFile)
            //{
            //    Wpf256.CustomControls.TaskDialog.ShowWarning("SE REQUIERE QUE SELECCIONE UN ARCHIVO PARA PROCESAR");
            //    return;
            //}
            if (objDoc.DocDate == new DateTime(2001, 01, 01))
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("DEBE INGRESAR LA FECHA DE VIGENCIA DE LA LISTA DE PRECIOS");
            }
            else
            {
                if (ReadFile & objDoc.LListID == 0 & ReadFile)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning("DEBE ESPECIFICAR EL TIPO DE LISTA QUE VA A PROCESAR");
                }
                else
                {
                    btnSearch.IsEnabled = false;
                    ucFile.IsEnabled = false;
                    LaboratoryID.IsEnabled = false;
                    DocDate.IsEnabled = false;
                    LListID.IsEnabled = false;
                    dtgViewL.GetFirstColumnEditable();
                    BrlDRO.Compras.brDocsPLabPricesList oBrl = new BrlDRO.Compras.brDocsPLabPricesList();
                    pgbProcess.Begin(40);
                    try
                    {
                        if (!ReadFile)
                        {
                            objDoc.PListID = objDoc.LListID == 0 ? 1 : objDoc.PListID;
                            oBrl.GetLabPricesListProds(objDoc.Products, objDoc.LaboratoryID, objDoc.PListID);
                        }
                        else
                        {
                            #region Leer Excel
                            pgbProcess.Update(10);
                            oBrl.GetLabPricesListExcel(objDoc.Products, ucFile.Text.ToString(),
                                LListID.oEntity.Cols.Where(x => x.ColNro != 0).ToList());
                            if (objDoc.Products.Count == 0)
                            {
                                Wpf256.CustomControls.TaskDialog.ShowWarning("DEBE REVISAR LA PLANILLA EXCEL","NO SE OBTUVO NINGUN REGISTRO");
                            }
                            else
                            {
                                List<EdlDRO.Compras.enLabPricesListLab> oLabPricesListLab = objDoc.Products.Select(x => new EdlDRO.Compras.enLabPricesListLab
                                {
                                    LaboratoryID = objDoc.LaboratoryID,
                                    Item = x.Item,
                                    LabCode = x.LabCode,
                                    DisCode = x.DisCode,
                                    AlfaBetaID = x.AlfaBetaID,
                                    LabProduct = x.LabProduct,
                                    LabDetail = x.LabDetail,
                                    BarCode = x.BarCode,
                                    Troquel = x.Troquel,
                                    Gtin = x.Gtin,
                                    Certificate = x.Certificate,
                                    DatAdic = x.DatAdic
                                }).ToList();
                                #endregion

                                //Wpf256.CustomControls.AutoMsgBox.Show("RELACIONANDO PRODUCTOS CON LA BASE DE DATOS", "", 3000);

                                #region Identificar Productos
                                pgbProcess.Update(20);
                                List<EdlDRO.Compras.enLabPricesListProd> oLabPricesListProd = oBrl.GetLabPricesListPFile(objDoc.PListID, oLabPricesListLab);
                                for (int y = 0; y < oLabPricesListProd.Count; y++)
                                {
                                    for (int z = 0; z < objDoc.Products.Count; z++)
                                    {
                                        if (oLabPricesListProd[y].Item == objDoc.Products[z].Item)
                                        {
                                            objDoc.Products[z].LabProdID = oLabPricesListProd[y].ProductID;
                                            objDoc.Products[z].ProductID = oLabPricesListProd[y].ProductID;
                                            objDoc.Products[z].ProductName = oLabPricesListProd[y].ProductName;
                                            objDoc.Products[z].Detail = oLabPricesListProd[y].Detail;
                                            objDoc.Products[z].Units = oLabPricesListProd[y].Units;
                                            objDoc.Products[z].PPriceLis = oLabPricesListProd[y].PriceLis;
                                            objDoc.Products[z].PDisc1 = oLabPricesListProd[y].Disc1;
                                            objDoc.Products[z].PDisc2 = oLabPricesListProd[y].Disc2;
                                            objDoc.Products[z].PDisc3 = oLabPricesListProd[y].Disc3;
                                            objDoc.Products[z].PDisc4 = oLabPricesListProd[y].Disc4;
                                            objDoc.Products[z].PQtyIng = oLabPricesListProd[y].QtyIng;
                                            objDoc.Products[z].PQtyPay = oLabPricesListProd[y].QtyPay;
                                            objDoc.Products[z].PPriceFix = oLabPricesListProd[y].PriceFix;
                                            break;
                                        }
                                    }
                                }
                                objDoc.UpdPriceLis();
                                pgbProcess.Update(30);
                                #endregion

                                #region Note
                                //LO ANULE EL 25/03/24////
                                //oBrl.GetLabPricesListPNote(objDoc.LaboratoryID, objDoc.LListID, objDoc.Products, Wpf256.bcApplication._UserLog);
                                /////////////////////////
                                #endregion
                            }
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
            if (objDoc.DocID != 0)
            {
                BrlDRO.Compras.brDocsPLabPricesList oBrl = new BrlDRO.Compras.brDocsPLabPricesList();
                try
                {
                    oBrl.GetDocLabPricesListProducts(objDoc.Products, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    oBrl.GetDocLabPricesListColsDefs(objDoc.ColsDefs, objDoc.DocID, Wpf256.bcApplication._UserLog);
                    ColsDefs.Clear();
                    ColsDefs.AddRange(objDoc.ColsDefs);
                    SetGrid(dtgViewL, false, objDoc.ColsDefs, objDoc.DocID);
                    SetGrid(dtgViewH, true, objDoc.ColsDefs, objDoc.DocID);
                    objDoc.LabFilter = true;
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region SetGrid
        private void SetGrid(DataGrid dtgBase, bool SetHeader, List<EdlDRO.enPLabPriceListCol> Cols, int LListID)
        {
            #region Visualizar Columnas
            bool ColHeaders = false;
            if (!SetHeader & ColsHed.Count == 0) ColHeaders = true;
            ScrollBarVisibility HorizontalScroll = ScrollBarVisibility.Hidden;
            double dtgWidth = LeftColsWidth;
            int i = 0;
            if (SetHeader)
            {
                //la grilla donde se muestran las columnas con los nombres del excel del laboratorio
                //necesita siempre iniciar con los nombres de columnas originales para poder ser setead
                //luego al final le cambiara los nombres
                foreach (var item in dtgBase.Columns)
                {
                    item.Header = ColsHed[i].Name;
                    i++;
                }
                i = 0;
            }
            foreach (var item in dtgBase.Columns)
            {
                string Header = item.Header.ToString().ToLower();
                if (ColHeaders)
                {
                    //se carga la collecion que se utilizara para cargar los nombres originales de las columnas
                    ColsHed.Add(new Edl256.enCollectionItems() { Name = Header });
                }
                if (i >= ColumnListIni)
                {
                    int ColID = i - (ColumnListIni - 1);
                    int ColNro = Cols.Where(x => x.ColID == ColID).Select(x => x.ColNro).First();
                    int ColWid = ColsDefs.Where(x => x.ColID == ColID).Select(x => x.ColWid).First();
                    item.Width = ColWid;
                    if (ColNro != 0 || Header == "observaciones")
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
                    if (Header == "observaciones") Cols.Where(x => x.ColID == ColID).ToList().ForEach(x => x.ColOrd = dtgBase.Columns.Count - 4 - ColumnListIni);
                    if (Header == "iex") Cols.Where(x => x.ColID == ColID).ToList().ForEach(x => x.ColOrd = dtgBase.Columns.Count - 3 - ColumnListIni);
                    if (Header == "dis") Cols.Where(x => x.ColID == ColID).ToList().ForEach(x => x.ColOrd = dtgBase.Columns.Count - 2 - ColumnListIni);
                    if (Header == "datos varios 1") Cols.Where(x => x.ColID == ColID).ToList().ForEach(x => x.ColOrd = dtgBase.Columns.Count - 1 - ColumnListIni);
                    if (Header == "datos varios 2") Cols.Where(x => x.ColID == ColID).ToList().ForEach(x => x.ColOrd = dtgBase.Columns.Count - 0 - ColumnListIni);
                    if (Header == "publico/lista" || Header == "publico c/iva") item.Header = LListID == 0 ? "PUBLICO/LISTA" : "PUBLICO C/IVA";
                    if (Header == "costo final" || Header == "costo c/iva") item.Header = LListID == 0 ? "COSTO FINAL" : "COSTO C/IVA";
                    if (Header == "costo x unid" || Header == "unid c/iva") item.Header = LListID == 0 ? "COSTO X UNID" : "UNID C/IVA";
                }
                i++;
            }
            dtgBase.HorizontalScrollBarVisibility = HorizontalScroll;
            #endregion

            #region Dimensionar Columnas
            dtgWidth = LListID == 0 ? dtgWidth - DescWidth - FlagWidth : dtgWidth;
            double adjdesc = dtgBase.Width - dtgWidth - BarScrollWidth;
            double adjnote = 0;
            if (adjdesc < 0)
            {
                adjnote = adjdesc;
                adjdesc = 0;
            }
            else
            {
                if (adjdesc > 200)
                {
                    adjnote = adjdesc - 200;
                    adjdesc = 200;
                }
            }
            double adjprod = adjdesc / 2;
            double adjpres = adjdesc / 2;
            i = 0;
            foreach (var item in dtgBase.Columns)
            {
                string Header = item.Header.ToString().ToLower();
                if (LListID == 0)
                {
                    if (Header == "descripcion") dtgBase.Columns[i].Visibility = Visibility.Hidden;
                    if (Header == "e") dtgBase.Columns[i].Visibility = Visibility.Hidden;
                    if (Header == "producto") dtgBase.Columns[i].Width = ProdWidth + adjprod;
                    if (Header == "presentacion") dtgBase.Columns[i].Width = PresWidth + adjpres;
                }
                else
                {
                    if (Header == "descripcion")
                    {
                        dtgBase.Columns[i].Visibility = Visibility.Visible;
                        dtgBase.Columns[i].Width = DescWidth + adjdesc;
                    }
                    if (Header == "e") dtgBase.Columns[i].Visibility = Visibility.Visible;
                    if (Header == "producto") dtgBase.Columns[i].Width = ProdWidth;
                    if (Header == "presentacion") dtgBase.Columns[i].Width = PresWidth;
                }
                if (Header == "observaciones") dtgBase.Columns[i].Width = NoteWidth + adjnote;
                i++;
            }
            #endregion

            #region Ordenar Columnas
            var SortedList = Cols.OrderBy(x => x.ColOrd).ToList();
            int ColOrden = 0;
            for (int j = 0; j < SortedList.Count; j++)
            {
                int ColID = SortedList[j].ColID;
                int ColOrd = SortedList[j].ColOrd;
                if (ColOrd != 0)
                {
                    ColOrden += 1;
                    int k = 0;
                    foreach (var item in dtgBase.Columns)
                    {
                        if (ColID + ColumnListIni - 1 == k)
                        {
                            //item.DisplayIndex = ColOrd + ColumnListIni - 1;
                            //item.DisplayIndex = ColID + ColumnListIni - 1;
                            item.DisplayIndex = ColOrden + ColumnListIni - 1;
                        }
                        k++;
                    }
                }
            }
            #endregion

            #region Renombrar Columnas
            if (SetHeader)
            {
                i = 0;
                foreach (var item in dtgBase.Columns)
                {
                    if (i >= ColumnListIni)
                    {
                        int ColID = i - (ColumnListIni - 1);
                        string Header = Cols.Where(x => x.ColID == ColID).Select(x => x.LabName).First();
                        item.Header = Header;
                    }
                    else
                    {
                        item.Header = "";
                    }
                    i++;
                }
            }
            #endregion

            #region Editables Columnas de Precios
            i = 0;
            foreach (var item in dtgViewL.Columns)
            {
                if (i > 9 & i < 30)
                {
                    item.IsReadOnly = ProcFile;
                }
                i++;
            }
            #endregion
        }
        #endregion

        #region LaboratoryID_RaiseValueChanged
        private void LaboratoryID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            int llistid = objDoc.LListID;
            if (FormAction != Wpf256.Forms.Action.Query & LaboratoryID.IsEnabled)
                objDoc.LListID = 0;
            LListID.UpdList(objDoc.LaboratoryID, llistid, true);
        }
        #endregion

        #region LListID_RaiseValueChanged
        private void LListID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            dtgViewL.HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;
            if (objDoc.DocID == 0)
            {
                if (LListID.oEntity.LListID != 0)
                {
                    objDoc.PListID = LListID.oEntity.PListID;
                    objDoc.Formula = LListID.oEntity.Formula;
                    objDoc.LListNote = LListID.oEntity.LListNote;
                    SetGrid(dtgViewL, false, LListID.oEntity.Cols, LListID.oEntity.LListID);
                    SetGrid(dtgViewH, true, LListID.oEntity.Cols, LListID.oEntity.LListID);
                }
                else
                {
                    objDoc.PListID = 0;
                    SetGrid(dtgViewL, false, ColsDefs, 0);
                    SetGrid(dtgViewH, true, ColsDefs, 0);
                }
            }
        }
        #endregion

        #region dtgViewL_DataGridColumnEdit
        private void dtgViewL_DataGridColumnEdit(object sender, RoutedEventArgs e)
        {
            if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            {
                dtgViewL.Columns[ColDescOrd].IsReadOnly = false;
                objDoc.UpdPriceLis();
            }
        }
        #endregion

        #region ValidFormSave FileAttachment
        public override string ValidFormSave()
        {
            if (objDoc.DocID == 0)
            {
                objDoc.ColsDefs.Clear();
                objDoc.ColsDefs.AddRange(LListID.oEntity.Cols);
            }
            string RetVal = "";
            string ProRep = "";
            for (int i = 0; i < objDoc.Products.Count; i++)
            {
                int productid = objDoc.Products[i].ProductID;
                string codlis = objDoc.Products[i].AlfaBetaID.ToString().Trim() + "*";
                if (objDoc.Products[i].LabCode != null)
                    codlis = codlis + objDoc.Products[i].LabCode.Trim() + "*";
                if (objDoc.Products[i].DisCode != null)
                    codlis = codlis + objDoc.Products[i].DisCode.Trim() + "*";
                if (objDoc.Products[i].BarCode != null)
                    codlis = codlis + objDoc.Products[i].BarCode.Trim() + "*";
                if (objDoc.Products[i].Troquel != null)
                    codlis = codlis + objDoc.Products[i].Troquel.Trim() + "*";
                if (objDoc.Products[i].Gtin != null)
                    codlis = codlis + objDoc.Products[i].Gtin.Trim() + "*";
                if (objDoc.Products[i].LabProduct != null)
                    codlis = codlis + objDoc.Products[i].LabProduct.Trim() + "*";
                if (objDoc.Products[i].LabDetail != null)
                    codlis = codlis + objDoc.Products[i].LabDetail.Trim() + "*";
                if (objDoc.Products[i].DatAdic != null)
                    codlis = codlis + objDoc.Products[i].DatAdic.Trim() + "*";
                for (int j = i + 1; j < objDoc.Products.Count; j++)
                {
                    if (objDoc.Products[i].ProductID != 0)
                    {
                        if (objDoc.Products[i].ProductID == objDoc.Products[j].ProductID)
                            ProRep = ProRep + Wpf256.BaseHelper.StrZero(i + 1, 3) + " " + Wpf256.BaseHelper.StrZero(j + 1, 3) + " " + objDoc.Products[i].ProdDesc + Environment.NewLine;
                    }
                    else
                    {
                        string codlab = objDoc.Products[j].AlfaBetaID.ToString().Trim() + "*";
                        if (objDoc.Products[j].LabCode != null)
                            codlab = codlab + objDoc.Products[j].LabCode.Trim() + "*";
                        if (objDoc.Products[j].DisCode != null)
                            codlab = codlab + objDoc.Products[j].DisCode.Trim() + "*";
                        if (objDoc.Products[j].BarCode != null)
                            codlab = codlab + objDoc.Products[j].BarCode.Trim() + "*";
                        if (objDoc.Products[j].Troquel != null)
                            codlab = codlab + objDoc.Products[j].Troquel.Trim() + "*";
                        if (objDoc.Products[j].Gtin != null)
                            codlab = codlab + objDoc.Products[j].Gtin.Trim() + "*";
                        if (objDoc.Products[j].LabProduct != null)
                            codlab = codlab + objDoc.Products[j].LabProduct.Trim() + "*";
                        if (objDoc.Products[j].LabDetail != null)
                            codlab = codlab + objDoc.Products[j].LabDetail.Trim() + "*";
                        if (objDoc.Products[j].DatAdic != null)
                            codlab = codlab + objDoc.Products[j].DatAdic.Trim() + "*";
                        if (codlis == codlab)
                        {
                            ProRep = ProRep + Wpf256.BaseHelper.StrZero(i + 1, 3) + " " + Wpf256.BaseHelper.StrZero(j + 1, 3) + " " + objDoc.Products[i].LabProdDesc + Environment.NewLine;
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
                if (String.IsNullOrEmpty(RetVal) && !String.IsNullOrEmpty(ucFile.Text))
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
        }
    }
}

