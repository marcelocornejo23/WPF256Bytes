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
    public class dgCboProductDrug : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboProductDrug));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlDRO.AlfaBeta.brProductDrugs oBrl = new BrlDRO.AlfaBeta.brProductDrugs();
            try
            {
                //EdlDRO.Ventas.dgTenderDetail obj = (EdlDRO.Ventas.dgTenderDetail)dgParent.Items[dgParent.SelectedIndex];
                EdlDRO.dgProdInfDetail obj = (EdlDRO.dgProdInfDetail)dgParent.Items[dgParent.SelectedIndex];
                List<EdlDRO.AlfaBeta.cmProductDrug> oEntities = oBrl.GetList(obj.DrugID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.PowerName).ThenBy(x => x.DosageName).ToList();
                foreach (EdlDRO.AlfaBeta.cmProductDrug oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.PDrugID,
                        Name = oEntity.PowerName.ToString(),
                        ValStr0 = oEntity.PowerName,
                        ValInt1 = oEntity.DosageID,
                        ValStr1 = oEntity.DosageName,
                        ValStr2 = oEntity.AMethName,
                        ValInt3 = oEntity.MUnitID,
                        ValStr3 = oEntity.MUnitName,
                        ValStr4 = oEntity.Power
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
            //EdlDRO.Ventas.dgTenderDetail obj = (EdlDRO.Ventas.dgTenderDetail)dgParent.Items[dgParent.SelectedIndex];
            try
            {
                EdlDRO.dgProdInfDetail obj = (EdlDRO.dgProdInfDetail)dgParent.Items[dgParent.SelectedIndex];
                obj.Power = oEntity.ValStr4;
                obj.DosageID = oEntity.ValInt1;
                obj.DosageName = oEntity.ValStr1;
                obj.MUnitID = oEntity.ValInt3;
                obj.MUnitName = oEntity.ValStr3;
                RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
            }
            catch { }
        }
        #endregion
    }
}
