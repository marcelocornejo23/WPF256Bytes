using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    public partial class cnRegsProdSerials : Wpf256.cnRegs
    {
        EdlDRO.cmRegProdSerial objReg;
        private bool ChkSNTInf;
        private int MinUnitPack = 3;
        private int WarehIDSnt = 2;
        private int WarehIDDis = 5;
        public cnRegsProdSerials()
        {
            _oEntContext = new EdlDRO.cmRegProdSerial();
            EdlDRO.cmRegProdSerial def = new EdlDRO.cmRegProdSerial();
            Edl256.InpcHelper.ResetProperties(def);
            def.BatchCopies = 1;
            def.StockID = 1;
            def.Ing = "IC";
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.cmRegProdSerial)_oEntContext;
            dtgReceivings.ItemsSource = objReg.Receivings;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgProducts.FormAction = Wpf256.Forms.Action.Insert;
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                ChkSNTInf = false;
                ProductName.IsEnabled = true;
                StockID.IsEnabled = true;
                Ing.IsEnabled = true;
                IngID.IsEnabled = true;
                btnSearch.IsEnabled = true;
                DocCauseID.IsEnabled = false;
                Note.IsEnabled = false;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                dtgProducts.ItemsSource = "";
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region ReInit
        public override void ReInit()
        {
            ChkProcess();
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                ucr.btnEnabled(true, true);
            }
        }
        #endregion

        #region BtnProduct
        private void BtnProduct_Click(object sender, RoutedEventArgs e)
        {
            BtnProductClick();
        }
        private void BtnProductClick()
        {
            ProductName.Visibility = ProductName.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
            ProductID.Visibility = ProductID.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
            BtnProduct.ToolTip = ProductName.Visibility == Visibility.Visible ? "BUSQUEDA POR PRODUCTO" : "BUSQUEDA POR SERIE";
        }
        #endregion

        #region ProductName_RaisePreSearch
        private void ProductName_RaisePreSearch(object sender, RoutedEventArgs e)
        {
            ProductName.RetValPreSearch = false;
            objReg.ProductName.Replace("+", "");
            if (objReg.ProductName.Length < 14)
            {
                ProductName.RetValPreSearch = true;
                objReg.Gln = System.Configuration.ConfigurationManager.AppSettings["EmpresaGLN"];
                objReg.Serie = "1234567";
                objReg.LabelGS1 = "(414) " + objReg.Gln + " (21) " + objReg.Serie;
            }
            else
            {
                EdlDRO.enGS1Code oGS1Code = BrlDRO.brGS1Code.ChkGS1Code(objReg.ProductName, objReg.GS1Separators);
                objReg.LabelGS1 = oGS1Code.GS1Code;
                if (oGS1Code.Lectura == oGS1Code.LabelCode & oGS1Code.Serie.Length != 0)
                {
                    if (!String.IsNullOrEmpty(oGS1Code.Gtin))
                        ProductName.RetValPreSearch = true;
                    else
                    {
                        objReg.ProductName = "";
                        objReg.Gln = oGS1Code.Gln;
                    }
                    objReg.Serie = oGS1Code.Serie;
                    if (oGS1Code.SepUno != 0) objReg.SepUno = oGS1Code.SepUno;
                    if (oGS1Code.SepDos != 0) objReg.SepDos = oGS1Code.SepDos;
                    if (!String.IsNullOrEmpty(oGS1Code.Lote))
                    {
                        Batch.IsEnabled = false;
                        objReg.GenBatch = true;
                        objReg.Batch = oGS1Code.Lote;
                        objReg.Gtin = oGS1Code.Gtin;
                        if (!String.IsNullOrEmpty(oGS1Code.FecVto))
                        {
                            VtoDate.IsEnabled = false;
                            try
                            {
                                int year = Edl256.Helper.ConvertToInt32("20" + oGS1Code.FecVto.Substring(0, 2));
                                int month = Edl256.Helper.ConvertToInt32(oGS1Code.FecVto.Substring(2, 2));
                                int day = Edl256.Helper.ConvertToInt32(oGS1Code.FecVto.Substring(4, 2));
                                objReg.VtoDate = new DateTime(year, month, day);
                            }
                            catch
                            {
                                objReg.VtoDate = new DateTime(2001, 01, 01);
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
                                objReg.ElaDate = new DateTime(year, month, day);
                            }
                            catch
                            {
                                objReg.ElaDate = new DateTime(2001, 01, 01);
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
                    Init();
                }
            }
        }
        #endregion

        #region ProductName_RaisePostSearch
        private void ProductName_RaisePostSearch(object sender, RoutedEventArgs e)
        {
            GetProduct();
        }
        private void GetProduct()
        {
            if (ProductName.oProduct != null && ProductName.oProduct.ProductID != 0)
            {
                objReg.ProductID = ProductName.oProduct.ProductID;
                objReg.ProductName = ProductName.oProduct.Name;
                objReg.Detail = ProductName.oProduct.Detail;
                objReg.Gtin = ProductName.oProduct.Gtin;
                objReg.BarCode = ProductName.oProduct.BarCode;
                objReg.Troquel = ProductName.oProduct.Troquel;
                objReg.HTypeID = ProductName.oProduct.HTypeID;
                objReg.CTempID = ProductName.oProduct.CTempID;
                objReg.CTypeID = ProductName.oProduct.CTypeID;
                objReg.STypeID = ProductName.oProduct.STypeID;
                objReg.Serialized = ProductName.oProduct.Serialized;
                objReg.SNTInf = ProductName.oProduct.SNTInf;
                objReg.Labelled = ProductName.oProduct.Labelled;
                objReg.UnitItem = ProductName.oProduct.UnitItem;
                objReg.UnitPack = ProductName.oProduct.UnitPack;
                objReg.LaboratoryName = ProductName.oProduct.LaboratoryName;
                objReg.DrugName = ProductName.oProduct.DrugName;
                objReg.GenPack = objReg.UnitPack >= MinUnitPack ? true : false;
                if (String.IsNullOrEmpty(objReg.Batch))
                {
                    Batch.IsEnabled = true;
                    VtoDate.IsEnabled = true;
                }
                GenPack.IsEnabled = objReg.Serialized;
                UnitPack.IsEnabled = objReg.Serialized;
                objReg.WarehID = objReg.Serialized & objReg.SNTInf ? WarehIDSnt : WarehIDDis;
                DocCauseID.IsEnabled = true;
                Note.IsEnabled = true;
            }
            else
            {
                string LabelGS1 = objReg.LabelGS1;
                objReg.ProductName = "";
                objReg.LabelGS1 = LabelGS1;
            }
            dtgProducts.cntIsRequired = objReg.Serialized;
        }
        #endregion

        #region ProductName_RaiseKeyDown
        private void ProductName_RaiseKeyDown(object sender, RoutedEventArgs e)
        {
            if (ProductName.InputKey == Key.Oem6 || ProductName.InputKey == Key.OemPlus)
            {
                objReg.GS1Separators.Add(new EdlDRO.enGS1Sep()
                {
                    Pos = objReg.ProductName.Length
                });
            }
        }
        #endregion

        #region ProductID_ValueChanged
        private void ProductID_HandlerValueChanged(object sender, RoutedEventArgs e)
        {
            if (objReg.ProductID != 0)
            {
                BrlDRO.brProductsSer oBrl = new BrlDRO.brProductsSer();
                try
                {
                    ProductName.oProduct = oBrl.GetByLabel(objReg.ProductID.ToString(), Wpf256.bcApplication._UserLog);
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

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            bool IsValid = false;
            if (objReg.Serialized & Keyboard.GetKeyStates(Key.CapsLock) == KeyStates.Toggled)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning("DEBE DESBLOQUEAR LAS MAYUSUCLAS EN EL TECLADO ANTES DE EMPEZAR A SERIALIZAR");
            }
            else
            {
                if (objReg.ProductID == 0)
                {
                    Wpf256.CustomControls.TaskDialog.Show("DEBE ESPECIFICAR EL PRODUCTO");
                }
                else
                {
                    if (objReg.StockID == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.Show("DEBE SELECCIONAR EL STOCK");
                    }
                    else
                    {
                        if (String.IsNullOrWhiteSpace(objReg.Batch))
                        {
                            Wpf256.CustomControls.TaskDialog.Show("DEBE ESPECIFICAR EL LOTE");
                        }
                        else
                        {
                            if (objReg.VtoDate == new DateTime(2001, 01, 01))
                            {
                                Wpf256.CustomControls.TaskDialog.Show("DEBE ESPECIFICAR EL VENCIMIENTO");
                            }
                            else
                            {
                                if (objReg.GenPack & objReg.UnitPack < MinUnitPack)
                                {
                                    Wpf256.CustomControls.TaskDialog.Show("LA CANTIDAD POR PACK DEBE SER MAYOR O IGUAL A " + MinUnitPack.ToString() + " UNIDADES");
                                }
                                else
                                {
                                    if (objReg.UnitPack >= MinUnitPack & !objReg.GenPack)
                                    {
                                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes("CONFIRME QUE NO SE GENERARAN PACKS") == MessageBoxResult.Yes)
                                            IsValid = true;
                                    }
                                    else
                                        IsValid = true;
                                }
                            }
                        }
                    }
                }
            }
            if (IsValid)
            {
                if (String.IsNullOrEmpty(objReg.PrinterLab))
                    PrinterLab.UpdList(MenuID, PrinterLab.cboParameter);
                BrlDRO.brRegProdSerials oBrl = new BrlDRO.brRegProdSerials();
                try
                {
                    if (objReg.SepUno != 0 & objReg.GS1Separators.Count == 0)
                    {
                        objReg.GS1Separators.Add(new EdlDRO.enGS1Sep() { Pos = objReg.SepUno });
                        if (objReg.SepDos != 0)
                            objReg.GS1Separators.Add(new EdlDRO.enGS1Sep() { Pos = objReg.SepDos });
                    }
                    pgbBegin(4);
                    pgbUpdate(3);
                    oBrl.GetSerReceivings(objReg, Wpf256.bcApplication._UserLog);
                    if (objReg.Receivings.Count == 0)
                    {
                        if (objReg.IngID == 0)
                            Wpf256.CustomControls.TaskDialog.Show("ESTE PRODUCTO NO SE ENCUENTRA PENDIENTE DE CONTROL");
                        else
                        if (Wpf256.CustomControls.TaskDialog.ShowNoYes("ESTE PRODUCTO NO SE ENCUENTRA PENDIENTE DE CONTROL" +
                            Environment.NewLine + Environment.NewLine + "DESEA AGREGARLO AL INGRESO " +
                             objReg.Ing + " " + Edl256.Helper.StrZero(objReg.IngID, 8)) == MessageBoxResult.Yes)
                        {
                            oBrl.AddProdSerials(objReg, Wpf256.bcApplication._UserLog);
                            if (objReg.Receivings.Count == 0)
                            {
                                Wpf256.CustomControls.TaskDialog.Show("EL INGRESO ASIGANADO NO SE ENCUENTRA REGISTRADO O ESTA ANULADO");
                            }
                            else
                            {
                                objReg.AddIngreso = true;
                                objReg.Retained = true;
                                DocCauseID.IsEnabled = false;
                            }
                        }
                    }
                    if (objReg.Receivings.Count != 0)
                    {
                        objReg.BatchID = objReg.Receivings[0].BatchID;
                        btnSearch.IsEnabled = false;
                        ProductName.IsEnabled = false;
                        StockID.IsEnabled = false;
                        Ing.IsEnabled = false;
                        IngID.IsEnabled = false;
                        WarehID.IsEnabled = false;
                        Batch.IsEnabled = false;
                        VtoDate.IsEnabled = false;
                        ElaDate.IsEnabled = false;
                        GenPack.IsEnabled = false;
                        UnitPack.IsEnabled = false;
                        objReg.ActSerials.AddRange(oBrl.GetSerActSerials(objReg.ProductID, Wpf256.bcApplication._UserLog));
                        if (objReg.GenPack)
                            Wpf256.CustomControls.TaskDialog.Show("SE GENERARAN PACKS CADA " + objReg.UnitPack.ToString() + " UNIDADES");
                        BeginWorkOrder();
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                finally
                {
                    pgbEnd();
                }
            }
        }
        #endregion

        #region BeginWorkOrder
        public void BeginWorkOrder()
        {
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                ucr.btnEnabled(true, true);
            }
            if (objReg.Serialized)
            {
                dtgProducts.ItemsSource = objReg.Products;
                dtgProducts.IsReadOnly = false;
                dtgProducts.SelectedIndex = 0;
                DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgProducts, 0, 0);
                if (FirstCell != null) FirstCell.Focus();
            }
            else
            {
                dtgReceivings.IsReadOnly = false;
                dtgReceivings.Columns[7].IsReadOnly = objReg.Retained;
                dtgReceivings.SelectedIndex = 0;
                DataGridCell FirstCell = Wpf256.DataGridHelper.GetCell(dtgReceivings, 0, objReg.Retained ? 8 : 7);
                if (FirstCell != null) FirstCell.Focus();
            }
        }
        #endregion

        #region dtgReceivings_DataGridCellValid
        private void dtgReceivings_DataGridCellValid(object sender, RoutedEventArgs e)
        {
            objReg.UpdSumQtyIng();
        }
        #endregion

        #region dtgProducts_DataGridBeginEdit
        private void dtgProducts_DataGridBeginEdit(object sender, RoutedEventArgs e)
        {
            try
            {
                EdlDRO.dgSerProduct obj = (EdlDRO.dgSerProduct)dtgProducts.Items[dtgProducts.SelectedIndex];
                obj.ProductBatch = objReg.Batch;
                obj.ProductSerie = objReg.Serie;
                obj.Retained = objReg.Incidence;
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
                    string MsgValid = BrlDRO.brGS1Code.ChkLabelCode(obj.LabelCode, objReg.GS1Separators,
                        objReg.Gtin, objReg.Gln, objReg.Batch, objReg.GenBatch, objReg.SNTInf, ChkSNTInf);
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
                        foreach (EdlDRO.enTraceCode item in objReg.ActSerials)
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
                        foreach (EdlDRO.dgSerProduct item in objReg.Products)
                        {
                            i++;
                            if (i != objReg.Products.Count & obj.TraceCode == item.TraceCode)
                            {
                                MsgValid = "ESTA SERIE YA ESTA REGISTRADA EN ESTA PANTALLA";
                                Wpf256.CustomControls.TaskDialog.ShowPassword(this, MsgValid);
                                break;
                            }
                        }
                    }
                    if (String.IsNullOrEmpty(MsgValid))
                    {
                        bool Flag = false;
                        obj.Quantity = objReg.UnitItem;
                        foreach (EdlDRO.dgSerReceiving item in objReg.Receivings.Where(x => !x.IsLocked))
                        {
                            if (item.QtyFal > 0)
                            {
                                obj.DocTyp = item.DocTyp;
                                obj.DocID = item.DocID;
                                if (obj.Retained)
                                    item.QtyRet += obj.Quantity;
                                else
                                    item.QtyApt += obj.Quantity;
                                Flag = true;
                                break;
                            }
                        }
                        if (!Flag)
                        {
                            foreach (EdlDRO.dgSerReceiving item in objReg.Receivings.Where(x => !x.IsLocked))
                            {
                                if (item.QtyRem == 0)
                                {
                                    obj.DocTyp = item.DocTyp;
                                    obj.DocID = item.DocID;
                                    if (obj.Retained)
                                        item.QtyRet += obj.Quantity;
                                    else
                                        item.QtyApt += obj.Quantity;
                                    Flag = true;
                                    break;
                                }
                            }
                        }
                        if (!Flag)
                        {
                            //SE AGREGA LA SERIE AL UNICO INGRESO QUE SE CARGO
                            //Y QUE YA ESTABA COMPLETO
                            EdlDRO.dgSerReceiving item = objReg.Receivings[0];
                            obj.DocTyp = item.DocTyp;
                            obj.DocID = item.DocID;
                            obj.Retained = true;
                            item.QtyRet += obj.Quantity;
                            Flag = true;
                        }
                        objReg.PackCount++;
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
                if (objReg.GenPack && objReg.UnitPack == objReg.PackCount)
                {
                    ProcPack();
                    setpack = true;
                }
                if (objReg.SumQtyRem > 0 & objReg.SumQtyFal == 0 & !objReg.AddIngreso)
                {
                    Wpf256.CustomControls.TaskDialog.Show("SE HA SERIALIZADO COMPLETAMENTE ESTE PRODUCTO");
                    if (setpack)
                    {
                        Init();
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

        #region ProcPack
        private void ProcPack()
        {
            try
            {
                objReg.SetPack = true;
                Process();
                PrintPack();
                objReg.SetPack = false;
                objReg.PackCount = 0;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region PrintPack
        private void PrintPack()
        {
            try
            {
                Reports.Productos.zplProdPack pkg = new Reports.Productos.zplProdPack();
                string zplcommand = pkg.CreateZplCommand(objReg.ProdPack, 1);
                if (String.IsNullOrEmpty(objReg.PrinterLab))
                {
                    //Wpf256.CustomControls.TaskDialog.ShowPassword(this, "SE GRABO LA ETIQUETA DEL PACK " + objReg.ProdPack.LabelCode);
                    Wpf256.CustomControls.TaskDialog.Show("SE GRABO LA ETIQUETA DEL PACK " + objReg.ProdPack.LabelCode);
                }
                else
                {
                    //Wpf256.CustomControls.TaskDialog.ShowPassword(this, "SE IMPRIMIRA LA ETIQUETA DEL PACK " + objReg.ProdPack.LabelCode);
                    Wpf256.CustomControls.TaskDialog.Show("SE IMPRIMIRA LA ETIQUETA DEL PACK " + objReg.ProdPack.LabelCode);
                    pkg.SendDataByPrinterName(zplcommand, objReg.PrinterLab);
                }
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            //if (string.IsNullOrEmpty(RetVal) & objReg.SumQtyRet > 0 & objReg.DocCauseID==0)
            //{
            //    RetVal = "EXISTEN UNIDADES RETENIDAS, DEBE DESCRIBIR LA CAUSA";
            //}
            if (string.IsNullOrEmpty(RetVal) & objReg.SumQtyRet > 0 & string.IsNullOrEmpty(objReg.Note))
            {
                RetVal = "EXISTEN UNIDADES RETENIDAS, DEBE DESCRIBIR LA CAUSA";
            }
            if (string.IsNullOrEmpty(RetVal))
            {
                if (objReg.Serialized)
                {
                    if (objReg.Products.Where(x => x.SerialID == 0 & !String.IsNullOrEmpty(x.LabelCode)).ToList().Count == 0)
                    {
                        RetVal = "NO EXISTEN SERIES PENDIENTES DE GRABACION";
                    }
                    else
                    {
                        if (String.IsNullOrEmpty(RetVal) & objReg.GenPack)
                        {
                            if (objReg.Products.Where(x => x.PackID == 0).Sum(x => x.Quantity) > 0)
                                RetVal = "*TODAVIA NO SE HA COMPLETADO EL PACK";
                        }
                        if (String.IsNullOrEmpty(RetVal) & objReg.SumQtyFal != 0)
                            RetVal = "*TODAVIA FALTAN UNIDADES PARA SERIALIZAR";
                    }
                }
                else
                {
                    if (objReg.SumQtyApt + objReg.SumQtyRet == 0)
                    {
                        RetVal = "NO SE INGRESARON UNIDADES";
                    }
                    else
                    {
                        if (objReg.SumQtyRem != objReg.SumQtyIng + objReg.SumQtyApt + objReg.SumQtyRet)
                            RetVal = "*HAY DIFERENCIA ENTRE LAS UNIDADES DEL REMITO Y LAS UNIDADES INGRESADAS";
                    }
                }
            }
            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            int RetVal = 0;
            try
            {
                InitAfterProcess = objReg.SumQtyFal > 0 ? false : true;
                pgbBegin(10);
                BrlDRO.brRegProdSerials oBrl = new BrlDRO.brRegProdSerials();
                RetVal = oBrl.UpdProdSerials(objReg, Wpf256.bcApplication._UserLog);
                pgbUpdate(5);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal.ToString();
        }
        #endregion

        #region ChkProcess
        private void ChkProcess()
        {
            foreach (var item in objReg.Receivings.Where(x => !x.IsLocked & (x.QtyApt + x.QtyRet) > 0))
            {
                item.IsLocked = true;
            }
            List<EdlDRO.dgSerReceiving> oCollection = new List<EdlDRO.dgSerReceiving>();
            foreach (EdlDRO.dgSerReceiving item in objReg.Receivings.Where(x => x.IsLocked & x.QtyFal > 0))
            {
                bool isfound = false;
                foreach (EdlDRO.dgSerReceiving itex in oCollection.Where(x => x.DocTyp == item.DocTyp &
                    x.DocID == item.DocID))
                {
                    isfound = true;
                }
                if (!isfound)
                {
                    oCollection.Add(new EdlDRO.dgSerReceiving()
                    {
                        DocTyp = item.DocTyp,
                        DocID = item.DocID,
                        Doc = item.Doc,
                        DocLet = item.DocLet,
                        DocPto = item.DocPto,
                        DocNum = item.DocNum,
                        ProductID = item.ProductID,
                        BatchID = item.BatchID,
                    });
                }
            }
            if (oCollection.Count > 0)
                objReg.Receivings.AddRange(oCollection);
        }
        #endregion

        #region Cancel
        public override void Cancel()
        {
            if (objReg.AddIngreso)
            {
                try
                {
                    pgbBegin(10);
                    BrlDRO.brRegProdSerials oBrl = new BrlDRO.brRegProdSerials();
                    oBrl.DelProdSerials(objReg, Wpf256.bcApplication._UserLog);
                    pgbUpdate(5);
                    pgbEnd();
                }
                catch (Exception exCmd)
                {
                    throw (exCmd);
                }
            }
        }
        #endregion

        #region btnPrint
        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrEmpty(objReg.PrinterLab))
            {
                Wpf256.CustomControls.TaskDialog.Show("NO SE HA SELECCIONADO LA IMPRESORA");
            }
            else
            {
                if (objReg.ProductID > 0 & objReg.BatchCopies > 0 & objReg.BatchQuantity > 1)
                {
                    EdlDRO.cmProdBatch objBatch = new EdlDRO.cmProdBatch()
                    {
                        ProductID = objReg.BatchID,
                        ProductName = objReg.ProductName,
                        Detail = objReg.Detail,
                        LaboratoryName = objReg.LaboratoryName,
                        DrugName = objReg.DrugName,
                        StockName = objReg.StockName,
                        Batch = objReg.Batch,
                        VtoDate = objReg.VtoDate,
                        Quantity = objReg.BatchQuantity
                    };
                    Reports.Productos.zplProdBatch pkg = new Reports.Productos.zplProdBatch();
                    string zplcmd = pkg.CreateZplCommand(objBatch);
                    for (int i = 0; i < objReg.BatchCopies; i++)
                    {
                        pkg.SendDataByPrinterName(zplcmd, objReg.PrinterLab);
                    }
                }
                else
                {
                    if (objReg.ProductID == 0)
                    {
                        Wpf256.CustomControls.TaskDialog.Show("DEBE ESPECIFICAR EL PRODUCTO");
                    }
                    else
                    {
                        if (objReg.BatchCopies < 1)
                        {
                            Wpf256.CustomControls.TaskDialog.Show("DEBE INGRESAR LA CANTIDAD DE COPIAS");
                        }
                        else
                        {
                            if (objReg.BatchQuantity < 1)
                            {
                                Wpf256.CustomControls.TaskDialog.Show("DEBE INGRESAR LA CANTIDAD");
                            }
                        }
                    }
                }
            }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

