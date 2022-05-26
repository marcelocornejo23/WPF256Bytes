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
using System.Windows.Input;
using Wpf256.CustomControls;

namespace AppDRO
{
    public class dgCboProductsPre : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboProductsPre));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlDRO.Ventas.brProducts oBrl = new BrlDRO.Ventas.brProducts();
            try
            {
                EdlDRO.Ventas.cmRegPricesCust objReg = (EdlDRO.Ventas.cmRegPricesCust)ucParent._oEntContext;
                List<EdlDRO.Ventas.dgProductPricesCust> oEntities = oBrl.GetProductsPre(objReg.CustomerID, SearchText, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderByDescending(x => x.Active).ThenBy(x => x.ProductName).ThenBy(x => x.Detail).ToList();
                foreach (EdlDRO.Ventas.dgProductPricesCust oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.ProductID,
                        IdStr = oEntity.ProductID.ToString(),
                        Name = oEntity.ProductName.ToString(),
                        Active = oEntity.Active,
                        ValStr0 = Wpf256.BaseHelper.StrZero(oEntity.ProductID, 5),
                        ValStr1 = oEntity.ProductName.ToString(),
                        ValStr2 = oEntity.Detail.ToString(),
                        ValStrh = oEntity.Detail,
                        ValInt3 = oEntity.LaboratoryID,
                        ValStr3 = oEntity.LaboratoryName.ToString(),
                        ValInt4 = oEntity.DrugID,
                        ValStr4 = oEntity.DrugName.ToString(),
                        ValInt5 = oEntity.Units,
                        ValStr5 = oEntity.Power.ToString(),
                        ValStr6 = oEntity.PTypeName.ToString(),
                        ValInt6 = oEntity.DosageID,
                        ValInt7 = oEntity.MUnitID,
                        ValInt8 = oEntity.HTypeID,
                        ValLog0 = (bool)oEntity.PriceUnq,
                        ValDec0 = oEntity.UnitPCost,
                        ValDec1 = oEntity.UnitPrice,
                        ValDec2 = oEntity.Disc1,
                        ValDec3 = oEntity.Disc2,
                        ValDec4 = oEntity.PTope,
                        ValInt9 = oEntity.CustomerID,
                        ValStr9 = oEntity.CustomerName.ToString(),
                        ValInta = oEntity.InvTypeID,
                        ValStra = oEntity.InvTypeName.ToString()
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
            EdlDRO.Ventas.dgProductPricesCust obj = (EdlDRO.Ventas.dgProductPricesCust)dgParent.Items[dgParent.SelectedIndex];
            obj.ProductName = oEntity.ValStr1;
            obj.Detail = oEntity.ValStrh;
            obj.LaboratoryID = oEntity.ValInt3;
            obj.LaboratoryName = oEntity.ValStr3;
            obj.DrugID = oEntity.ValInt4;
            obj.DrugName = oEntity.ValStr4;
            obj.Units = oEntity.ValInt5;
            obj.Power = oEntity.ValStr5;
            obj.PTypeName = oEntity.ValStr6;
            obj.DosageID = oEntity.ValInt6;
            obj.MUnitID = oEntity.ValInt7;
            obj.HTypeID = oEntity.ValInt8;
            obj.PriceUnq = oEntity.ValLog0;
            obj.UnitPCost = oEntity.ValDec0;
            obj.UnitPrice = oEntity.ValDec1;
            obj.Disc1 = oEntity.ValDec2;
            obj.Disc2 = oEntity.ValDec3;
            obj.PTope = oEntity.ValDec4;
            obj.CustomerID = oEntity.ValInt9;
            obj.CustomerName = oEntity.ValStr9;
            obj.InvTypeID = oEntity.ValInta;
            obj.InvTypeName = oEntity.ValStra;
            obj.PriceFin = obj.UnitPrice - Math.Round(obj.UnitPrice * obj.Disc1 / 100, obj.Decimals) -
                Math.Round((obj.UnitPrice - Math.Round(obj.UnitPrice * obj.Disc1 / 100, 2)) * obj.Disc2 / 100, obj.Decimals);
            obj.PriceUni = Math.Round(obj.PriceFin / obj.Units, obj.Decimals);
            obj.UtiPriceFin = obj.UnitPCost > 0 ? 100 + (obj.Price * 100 / obj.UnitPCost) : 0;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }
}
