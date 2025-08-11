using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace AppDRO
{
    public class dgCboProductsSer : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboProductsSer));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlDRO.brProductsSer oBrl = new BrlDRO.brProductsSer();
            try
            {
                int SearchSource = 0;
                EdlDRO.cmDocsStock objParent = (EdlDRO.cmDocsStock)ucParent._oEntContext;
                bool ChkActive = objParent.DocTyp == "PD" || objParent.DocTyp == "ID" ? false : true;
                int StockProdID = objParent.StockID;
                if (objParent.DocTyp == "TR")
                {
                    EdlDRO.cmDocTransfers objDoc = (EdlDRO.cmDocTransfers)ucParent._oEntContext;
                    StockProdID = objDoc.StockProdID;
                }
                List<EdlDRO.dgProdSerDetail> oEntities = oBrl.GetList(SearchText, SearchByID, SearchSource, StockProdID, Wpf256.bcApplication._UserLog);
                if (objParent.DocTyp == "ID")
                {
                    if (oEntities.Count == 0)
                        ValidMsg = "ESTE PRODUCTO NO SE ENCUENTRA REGISTRADO";
                    else
                    {
                        oEntities.Update(x => x.WarehID = 9).ToList();
                        oEntities.Update(x => x.WarehName = "DEV.VENTAS").ToList();
                    }
                }
                if ((dgParent.FormAction == Wpf256.Forms.Action.Insert || dgParent.FormAction == Wpf256.Forms.Action.Update) & !SearchByID)
                {
                    if (oEntities.Count == 1)
                    {
                        if (oEntities[0].PackID != 0 || oEntities[0].SerialID != 0)
                        {
                            if (!oEntities[0].Active & ChkActive)
                                ValidMsg = oEntities[0].PackID != 0 ? "ESTA PACK NO SE ENCUENTRA ACTIVO" : "ESTA SERIE NO SE ENCUENTRA ACTIVA" +
                                    Environment.NewLine + oEntities[0].LabelGS1;
                            else
                            {
                                if (StockProdID != oEntities[0].StockID & ChkActive)
                                {
                                    ValidMsg = oEntities[0].PackID != 0 ? "ESTA PACK PERTENECE AL STOCK " : "ESTA SERIE PERTENECE AL STOCK " +
                                        oEntities[0].StockName + Environment.NewLine + oEntities[0].LabelGS1;
                                }
                            }
                            switch (objParent.DocTyp)
                            {
                                case "FV":
                                    if (oEntities[0].WarehID == 7000)
                                        ValidMsg = oEntities[0].PackID != 0 ? "ESTA PACK " : "ESTA SERIE " +
                                            "NO PERTENECE AL DEPOSITO DE DISTRIBUCION" +
                                            Environment.NewLine + oEntities[0].LabelGS1;
                                    break;
                                case "AN":
                                    if (oEntities[0].WarehID == 11)
                                        ValidMsg = oEntities[0].PackID != 0 ? "ESTA PACK " : "ESTA SERIE " +
                                            "YA PERTENECE AL DEPOSITO DE FALTANTES" +
                                            Environment.NewLine + oEntities[0].LabelGS1;
                                    break;
                                case "AP":
                                    if (oEntities[0].WarehID != 11)
                                        ValidMsg = oEntities[0].PackID != 0 ? "ESTA PACK " : "ESTA SERIE " +
                                            "NO PERTENECE AL DEPOSITO DE FALTANTES" +
                                            Environment.NewLine + oEntities[0].LabelGS1;
                                    break;
                                case "OT":
                                    if (oEntities[0].WarehID == 10)
                                        ValidMsg = oEntities[0].PackID != 0 ? "ESTA PACK " : "ESTA SERIE " +
                                            "YA PERTENECE AL DEPOSITO DE DESTRUCCION" +
                                            Environment.NewLine + oEntities[0].LabelGS1;
                                    break;
                                case "OD":
                                    if (oEntities[0].WarehID == 9)
                                        ValidMsg = oEntities[0].PackID != 0 ? "ESTA PACK " : "ESTA SERIE " +
                                            "YA PERTENECE AL DEPOSITO DE DEVOLUCIONES A PROVEEDORES" +
                                            Environment.NewLine + oEntities[0].LabelGS1;
                                    break;
                            }
                        }
                        else
                        {
                            if (oEntities[0].QtyDisp == 0 & ChkActive)
                            {
                                ValidMsg = "EL PRODUCTO " + oEntities[0].ProdDesc + " NO TIENE STOCK DISPONIBLE";
                            }
                        }
                    }
                }
                if (ValidMsg == "")
                {
                    var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.ProductName).ToList();
                    foreach (EdlDRO.dgProdSerDetail oEntity in SortedList)
                    {
                        _oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.ProductID,
                            IdStr = oEntity.ProductID.ToString(),
                            Name = objParent.DocTyp == "FV" ? oEntity.ProdDesc.ToString() : oEntity.ProductName.ToString(),
                            Active = oEntity.Active,
                            ValStr0 = oEntity.ProductID.ToString(),
                            ValStr1 = oEntity.ProductName.ToString(),
                            ValStr2 = oEntity.Detail.ToString(),
                            ValStr3 = oEntity.Batch.ToString(),
                            ValStr4 = Wpf256.BaseHelper.ConvertToDD_MM_YY(oEntity.VtoDate),
                            ValStr5 = oEntity.BarCode.ToString(),
                            ValStr6 = oEntity.Troquel.ToString(),
                            ValStr7 = oEntity.Gtin.ToString(),
                            ValStr8 = oEntity.StockName.ToString(),
                            ValStr9 = oEntity.WarehName.ToString(),
                            ValStrc = oEntity.TraceCode.ToString(),
                            ValStrd = oEntity.LabelCode.ToString(),
                            ValStre = oEntity.LabelPack.ToString(),
                            ValStrf = oEntity.LabelGS1.ToString(),
                            ValInt0 = oEntity.PackID,
                            ValInt1 = oEntity.SerialID,
                            ValInt2 = oEntity.BatchID,
                            ValInt3 = oEntity.SerieLength,
                            ValInt4 = oEntity.StockID,
                            ValInt5 = oEntity.WarehID,
                            ValInt6 = oEntity.UnitItem,
                            ValInt9 = oEntity.QtyDisp,
                            ValLog0 = oEntity.SNTInf,
                            ValLog1 = oEntity.Serialized,
                            ValLog2 = oEntity.Labelled,
                            ValDte0 = oEntity.VtoDate,
                            ValInt7 = oEntity.Units
                        });
                    }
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
        #endregion

        #region ValueChanged
        public override void ValueChanged()
        {
            this.contador = this.contador + 1;
            //if (this.contador > 1)
            //{
            //    int a = 1;
            //}
            EdlDRO.dgProdSerDetail obj = (EdlDRO.dgProdSerDetail)dgParent.Items[dgParent.SelectedIndex];
            obj.ProductID = (int)oEntity.IdInt;
            obj.ProductName = oEntity.ValStr1;
            obj.Detail = oEntity.ValStr2;
            obj.BarCode = oEntity.ValStr5;
            obj.Troquel = oEntity.ValStr6;
            obj.Gtin = oEntity.ValStr7;
            obj.Active = (bool)oEntity.Active;
            obj.StockName = oEntity.ValStr8;
            obj.WarehName = oEntity.ValStr9;
            obj.TraceCode = oEntity.ValStrc;
            obj.LabelCode = oEntity.ValStrd;
            obj.LabelPack = oEntity.ValStre;
            obj.PackID = oEntity.ValInt0;
            obj.SerialID = oEntity.ValInt1;
            obj.SerieLength = oEntity.ValInt3;
            obj.StockID = oEntity.ValInt4;
            obj.WarehID = oEntity.ValInt5;
            obj.SNTInf = oEntity.ValLog0;
            obj.Serialized = oEntity.ValLog1;
            obj.Labelled = oEntity.ValLog2;
            obj.QtyDisp = oEntity.ValInt9;
            obj.UnitItem = oEntity.ValInt6;
            obj.Batch = oEntity.ValStr3;
            obj.BatchID = oEntity.ValInt2;
            obj.VtoDate = oEntity.ValDte0;
            obj.ExpDate = Wpf256.BaseHelper.ConvertToYYMM(oEntity.ValDte0);
            obj.Units = oEntity.ValInt7;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }

    public class dgCboProdPackSer : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboProdPackSer));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlDRO.brProductsSer oBrl = new BrlDRO.brProductsSer();
            try
            {
                int SearchSource = 2;   //busqueda de series
                EdlDRO.cmRegProdPack objParent = (EdlDRO.cmRegProdPack)ucParent._oEntContext;
                int StockProdID = objParent.StockID;
                List<EdlDRO.dgProdSerDetail> oEntities = oBrl.GetList(SearchText, SearchByID, SearchSource, StockProdID, Wpf256.bcApplication._UserLog);
                if (oEntities.Count == 1)
                {
                    if (oEntities[0].ProductID != objParent.ProductID)
                    {
                        ValidMsg = "CORRESPONDE AL PRODUCTO " + oEntities[0].ProdDesc;
                    }
                    else
                    {
                        if (oEntities[0].BatchID != objParent.BatchID)
                        {
                            ValidMsg = "LOTE " + oEntities[0].Batch;
                        }
                        else
                        {
                            if (!oEntities[0].Active)
                            {
                                ValidMsg = "NO SE ENCUENTRA ACTIVA";
                            }
                            else
                            {
                                if (oEntities[0].SerialPackID != 0)
                                {
                                    ValidMsg = "YA SE ENCUENTRA INCLUIDA EN EL PACK " + Edl256.Helper.StrZero(oEntities[0].SerialPackID, 7);
                                }
                                else
                                {
                                    if (oEntities[0].StockID != objParent.StockID)
                                    {
                                        ValidMsg = "PERTENECE AL STOCK " + oEntities[0].StockName;
                                    }
                                    else
                                    {
                                        if (oEntities[0].WarehID != objParent.WarehID)
                                        {
                                            ValidMsg = "PERTENECE AL DEPOSITO " + oEntities[0].WarehName;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    if (!String.IsNullOrEmpty(ValidMsg))
                    {
                        ValidMsg = oEntities[0].LabelGS1 + Environment.NewLine + Environment.NewLine + ValidMsg;
                    }
                }
                if (String.IsNullOrEmpty(ValidMsg))
                {
                    var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.ProductName).ToList();
                    foreach (EdlDRO.dgProdSerDetail oEntity in SortedList)
                    {
                        _oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.ProductID,
                            IdStr = oEntity.ProductID.ToString(),
                            Name = oEntity.ProductName.ToString(),
                            Active = oEntity.Active,
                            ValStr0 = oEntity.ProductID.ToString(),
                            ValStr1 = oEntity.ProductName.ToString(),
                            ValStr2 = oEntity.Detail.ToString(),
                            ValStr3 = oEntity.Batch.ToString(),
                            ValStr4 = Wpf256.BaseHelper.ConvertToDD_MM_YY(oEntity.VtoDate),
                            ValStr5 = oEntity.BarCode.ToString(),
                            ValStr6 = oEntity.Troquel.ToString(),
                            ValStr7 = oEntity.Gtin.ToString(),
                            ValStr8 = oEntity.StockName.ToString(),
                            ValStr9 = oEntity.WarehName.ToString(),
                            ValStrc = oEntity.TraceCode.ToString(),
                            ValStrd = oEntity.LabelCode.ToString(),
                            ValStre = oEntity.LabelPack.ToString(),
                            ValStrf = oEntity.LabelGS1.ToString(),
                            ValInt0 = oEntity.PackID,
                            ValInt1 = oEntity.SerialID,
                            ValInt2 = oEntity.BatchID,
                            ValInt3 = oEntity.SerieLength,
                            ValInt4 = oEntity.StockID,
                            ValInt5 = oEntity.WarehID,
                            ValInt6 = oEntity.UnitItem,
                            ValInt9 = oEntity.QtyDisp,
                            ValLog0 = oEntity.SNTInf,
                            ValLog1 = oEntity.Serialized,
                            ValLog2 = oEntity.Labelled,
                            ValDte0 = oEntity.VtoDate
                        });
                    }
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
        #endregion

        #region ValueChanged
        public override void ValueChanged()
        {
            EdlDRO.dgProdSerDetail obj = (EdlDRO.dgProdSerDetail)dgParent.Items[dgParent.SelectedIndex];
            obj.ProductID = (int)oEntity.IdInt;
            obj.ProductName = oEntity.ValStr1;
            obj.Detail = oEntity.ValStr2;
            obj.BarCode = oEntity.ValStr5;
            obj.Troquel = oEntity.ValStr6;
            obj.Gtin = oEntity.ValStr7;
            obj.Active = (bool)oEntity.Active;
            obj.StockName = oEntity.ValStr8;
            obj.WarehName = oEntity.ValStr9;
            obj.TraceCode = oEntity.ValStrc;
            obj.LabelCode = oEntity.ValStrd;
            obj.LabelPack = oEntity.ValStre;
            obj.PackID = oEntity.ValInt0;
            obj.SerialID = oEntity.ValInt1;
            obj.SerieLength = oEntity.ValInt3;
            obj.StockID = oEntity.ValInt4;
            obj.WarehID = oEntity.ValInt5;
            obj.SNTInf = oEntity.ValLog0;
            obj.Serialized = oEntity.ValLog1;
            obj.Labelled = oEntity.ValLog2;
            obj.QtyDisp = oEntity.ValInt9;
            obj.UnitItem = oEntity.ValInt6;
            obj.Batch = oEntity.ValStr3;
            obj.BatchID = oEntity.ValInt2;
            obj.VtoDate = oEntity.ValDte0;
            obj.ExpDate = Wpf256.BaseHelper.ConvertToYYMM(oEntity.ValDte0);
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }

    public class dgCboProductsCon : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboProductsCon));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            ValidPassword = true;
            BrlDRO.brProductsSer oBrl = new BrlDRO.brProductsSer();
            try
            {
                int SearchSource = 0;
                EdlDRO.cmDocStockControl objParent = (EdlDRO.cmDocStockControl)ucParent._oEntContext;
                List<EdlDRO.dgProdSerDetail> oEntities = oBrl.GetList(SearchText, SearchByID, SearchSource, objParent.StockID, Wpf256.bcApplication._UserLog);
                if (oEntities.Count == 0)
                {
                    EdlDRO.dgProdSerDetail oEntity = new EdlDRO.dgProdSerDetail();
                    Edl256.InpcHelper.ResetProperties(oEntity);
                    if (SearchText.Length >= 16)
                    {
                        //busca el producto por gtin
                        BrlDRO.brProducts oBiz = new BrlDRO.brProducts();
                        List<EdlDRO.enProduct> oProducts = oBiz.GetList(0, SearchText.Substring(2, 14), Wpf256.bcApplication._UserLog);
                        if (oProducts.Count == 1)
                        {
                            oEntity.ProductID = oProducts[0].ProductID;
                            oEntity.ProductName = oProducts[0].Name;
                            oEntity.Detail = oProducts[0].Detail;
                        }
                        else oEntity.ProductName = "NO IDENTIFICADO";
                    }
                    else oEntity.ProductName = "NO IDENTIFICADO";
                    oEntity.LabelCode = SearchText;
                    oEntity.BarCode = SearchText;
                    oEntity.UnitItem = 1;
                    AlertMsg = "ESTE PRODUCTO NO SE ENCUENTRA REGISTRADO EN EL SISTEMA";
                    oEntities.Add(oEntity);
                }
                else
                {
                    if (oEntities.Count == 1)
                    {
                        if (oEntities[0].PackID != 0 || oEntities[0].SerialID != 0)
                        {
                            if (objParent.ProductID != 0 & objParent.ProductID != oEntities[0].ProductID)
                                AlertMsg = oEntities[0].PackID != 0 ? "ESTA PACK" : "ESTA SERIE" +
                                    " NO COINCIDE CON EL PRODUCTO QUE SE ESTA CONTROLANDO" +
                                    Environment.NewLine + oEntities[0].LabelGS1;
                            else
                            {
                                if (objParent.StockID != oEntities[0].StockID)
                                    AlertMsg = oEntities[0].PackID != 0 ? "ESTA PACK" : "ESTA SERIE" +
                                        " NO COINCIDE CON EL STOCK QUE SE ESTA CONTROLANDO" +
                                        Environment.NewLine + oEntities[0].LabelGS1;
                                else
                                {
                                    if (objParent.WarehID != oEntities[0].WarehID)
                                        AlertMsg = oEntities[0].PackID != 0 ? "ESTA PACK" : "ESTA SERIE" +
                                            " NO COINCIDE CON EL DEPOSITO QUE SE ESTA CONTROLANDO" +
                                            Environment.NewLine + oEntities[0].LabelGS1;
                                    else
                                    {
                                        if (objParent.CTempID != 0 & objParent.CTempID != oEntities[0].CTempID)
                                            AlertMsg = oEntities[0].PackID != 0 ? "ESTA PACK" : "ESTA SERIE" +
                                                " NO COINCIDE CON LA TEMPERATURA QUE SE ESTA CONTROLANDO" +
                                                Environment.NewLine + oEntities[0].LabelGS1;
                                        else
                                        {
                                            if (!oEntities[0].Active)
                                                AlertMsg = oEntities[0].PackID != 0 ? "ESTA PACK NO SE ENCUENTRA ACTIVO" : "ESTA SERIE NO SE ENCUENTRA ACTIVA" +
                                                    Environment.NewLine + oEntities[0].LabelGS1;
                                        }
                                    }
                                }
                            }

                        }
                    }
                }
                var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.ProductName).ToList();
                foreach (EdlDRO.dgProdSerDetail oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.ProductID,
                        IdStr = oEntity.ProductID.ToString(),
                        Name = oEntity.ProdDesc.ToString(),
                        Active = oEntity.Active,
                        ValStr0 = oEntity.ProductID.ToString(),
                        ValStr1 = oEntity.ProductName.ToString(),
                        ValStr2 = oEntity.Detail.ToString(),
                        ValStr3 = oEntity.Batch.ToString(),
                        ValStr4 = Wpf256.BaseHelper.ConvertToDD_MM_YY(oEntity.VtoDate),
                        ValStr5 = oEntity.BarCode.ToString(),
                        ValStr6 = oEntity.Troquel.ToString(),
                        ValStr7 = oEntity.Gtin.ToString(),
                        ValStr8 = oEntity.StockName.ToString(),
                        ValStr9 = oEntity.WarehName.ToString(),
                        ValStrc = oEntity.TraceCode.ToString(),
                        ValStrd = oEntity.LabelCode.ToString(),
                        ValStre = oEntity.LabelPack.ToString(),
                        ValStrf = oEntity.LabelGS1.ToString(),
                        ValInt0 = oEntity.PackID,
                        ValInt1 = oEntity.SerialID,
                        ValInt2 = oEntity.BatchID,
                        ValInt3 = oEntity.SerieLength,
                        ValInt4 = oEntity.StockID,
                        ValInt5 = oEntity.WarehID,
                        ValInt6 = oEntity.UnitItem,
                        ValInt9 = oEntity.QtyDisp,
                        ValLog0 = oEntity.SNTInf,
                        ValLog1 = oEntity.Serialized,
                        ValLog2 = oEntity.Labelled,
                        ValDte0 = oEntity.VtoDate
                    });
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
        #endregion

        #region ValueChanged
        public override void ValueChanged()
        {
            EdlDRO.dgProdSerDetail obj = (EdlDRO.dgProdSerDetail)dgParent.Items[dgParent.SelectedIndex];
            obj.ProductID = (int)oEntity.IdInt;
            obj.ProductName = oEntity.ValStr1;
            obj.Detail = oEntity.ValStr2;
            obj.BarCode = oEntity.ValStr5;
            obj.Troquel = oEntity.ValStr6;
            obj.Gtin = oEntity.ValStr7;
            obj.Active = (bool)oEntity.Active;
            obj.StockName = oEntity.ValStr8;
            obj.WarehName = oEntity.ValStr9;
            obj.TraceCode = oEntity.ValStrc;
            obj.LabelCode = oEntity.ValStrd;
            obj.LabelPack = oEntity.ValStre;
            obj.PackID = oEntity.ValInt0;
            obj.SerialID = oEntity.ValInt1;
            obj.SerieLength = oEntity.ValInt3;
            obj.StockID = oEntity.ValInt4;
            obj.WarehID = oEntity.ValInt5;
            obj.SNTInf = oEntity.ValLog0;
            obj.Serialized = oEntity.ValLog1;
            obj.Labelled = oEntity.ValLog2;
            obj.QtyDisp = oEntity.ValInt9;
            obj.UnitItem = oEntity.ValInt6;
            obj.Batch = oEntity.ValStr3;
            obj.BatchID = oEntity.ValInt2;
            obj.VtoDate = oEntity.ValDte0;
            obj.ExpDate = Wpf256.BaseHelper.ConvertToYYMM(oEntity.ValDte0);
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }
}