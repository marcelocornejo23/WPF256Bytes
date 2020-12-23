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
    //public class dgCboProductsInf : Wpf256.CustomControls.dgComboMul
    //{
    //    #region RaiseValueChanged
    //    public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
    //        typeof(RoutedEventHandler), typeof(dgCboProductsInf));
    //    public event RoutedEventHandler RaiseValueChanged
    //    {
    //        add { AddHandler(RaiseValueChangedEvent, value); }
    //        remove { RemoveHandler(RaiseValueChangedEvent, value); }
    //    }
    //    #endregion

    //    #region GetList
    //    public override void GetList()
    //    {
    //        BrlDRO.brProductsInf oBrl = new BrlDRO.brProductsInf();
    //        try
    //        {
    //            List<EdlDRO.cmProduct> oEntities = oBrl.GetList(SearchText, SearchByID, Wpf256.bcApplication._UserLog);
    //            var SortedList = oEntities.OrderBy(x => x.Name).ToList();
    //            foreach (EdlDRO.cmProduct oEntity in SortedList)
    //            {
    //                _oItems.Add(new Edl256.edComboBox()
    //                {
    //                    IdInt = oEntity.ProductID,
    //                    IdStr = oEntity.ProductID.ToString(),
    //                    Name = oEntity.Name.ToString(),
    //                    Active = oEntity.Active,
    //                    ValStr0 = oEntity.ProductID.ToString(),
    //                    ValStr1 = oEntity.Name.ToString(),
    //                    ValStr2 = oEntity.Detail.ToString(),
    //                    ValStrh = oEntity.Detail,
    //                    ValInt0 = oEntity.Units,
    //                    ValInt3 = oEntity.LaboratoryID,
    //                    ValStr3 = oEntity.LaboratoryName.ToString(),
    //                    ValInt4 = oEntity.DrugID,
    //                    ValStr4 = oEntity.DrugName.ToString(),
    //                    ValInt5 = oEntity.DosageID,
    //                    ValStr5 = oEntity.DosageName,
    //                    ValInt6 = oEntity.MUnitID,
    //                    ValStr6 = oEntity.MUnitName,
    //                    ValInt7 = oEntity.CTempID,
    //                    ValStr7 = oEntity.CTempName,
    //                    ValStrf = oEntity.CTempNote,
    //                    ValInt8 = oEntity.CTypeID,
    //                    ValStr8 = oEntity.CTypeName,
    //                    ValInt9 = oEntity.STypeID,
    //                    ValStr9 = oEntity.STypeName,
    //                    ValStra = oEntity.Gtin,
    //                    ValStrb = oEntity.BarCode,
    //                    ValStrc = oEntity.Troquel,
    //                    ValStrd = oEntity.Certificate,
    //                    ValStre = oEntity.Power,
    //                    ValInt2 = oEntity.UTypeID,
    //                    ValStrg = oEntity.UTypeName,
    //                    ValLog0 = (bool)oEntity.SNTInf,
    //                    ValLog1 = (bool)oEntity.Serialized,
    //                    ValLog2 = (bool)oEntity.Labelled,
    //                    ValLog3 = (bool)oEntity.TempLack,
    //                    ValLog4 = (bool)oEntity.Fragile,
    //                });
    //            }
    //        }
    //        catch (Exception exCmd)
    //        {
    //            Wpf256.CustomControls.TaskDialog.ShowException(exCmd);
    //        }
    //        finally
    //        {
    //            oBrl = null;
    //        }
    //    }
    //    #endregion

    //    #region ValueChanged
    //    public override void ValueChanged()
    //    {
    //        this.contador = this.contador + 1;
    //        //if (this.contador > 1)
    //        //{
    //        //    int a = 1;
    //        //}
    //        EdlDRO.dgProdInfDetail obj = (EdlDRO.dgProdInfDetail)dgParent.Items[dgParent.SelectedIndex];
    //        obj.ProductName = oEntity.ValStr1;
    //        // mostraba el titulo presentacion y despues detail
    //        obj.Detail = oEntity.ValStrh;
    //        obj.Units = oEntity.ValInt0;
    //        obj.UTypeID = oEntity.ValInt2;
    //        obj.UTypeName = oEntity.ValStrg;
    //        obj.LaboratoryID = oEntity.ValInt3;
    //        obj.LaboratoryName = oEntity.ValStr3;
    //        obj.DrugID = oEntity.ValInt4;
    //        obj.DrugName = oEntity.ValStr4;
    //        obj.DosageID = oEntity.ValInt5;
    //        obj.DosageName = oEntity.ValStr5;
    //        obj.MUnitID = oEntity.ValInt6;
    //        obj.MUnitName = oEntity.ValStr6;
    //        obj.CTempID = oEntity.ValInt7;
    //        obj.CTempName = oEntity.ValStr7;
    //        obj.CTempNote = oEntity.ValStrf;
    //        obj.CTypeID = oEntity.ValInt8;
    //        obj.CTypeName = oEntity.ValStr8;
    //        obj.STypeID = oEntity.ValInt9;
    //        obj.STypeName = oEntity.ValStr9;
    //        obj.Gtin = oEntity.ValStra;
    //        obj.BarCode = oEntity.ValStrb;
    //        obj.Troquel = oEntity.ValStrc;
    //        obj.Certificate = oEntity.ValStrd;
    //        obj.Power = oEntity.ValStre;
    //        obj.SNTInf = oEntity.ValLog0;
    //        obj.Serialized = oEntity.ValLog1;
    //        obj.Labelled = oEntity.ValLog2;
    //        obj.TempLack = oEntity.ValLog3;
    //        obj.Fragile = oEntity.ValLog4;

    //        obj.BasePrice = (Decimal)512.80;
    //        obj.Disc1 = (Decimal)20.30;
    //        obj.Disc2 = (Decimal)10.00;
    //        RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
    //    }
    //    #endregion
    //}
}
