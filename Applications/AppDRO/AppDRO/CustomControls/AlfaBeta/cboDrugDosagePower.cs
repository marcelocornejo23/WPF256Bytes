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
    public class dgCboPowerDosage: Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboPowerDosage));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlDRO.AlfaBeta.brDrugDosagePower oBrl = new BrlDRO.AlfaBeta.brDrugDosagePower();
            try
            {
                EdlDRO.dgProdInfDetail obj = (EdlDRO.dgProdInfDetail)dgParent.Items[dgParent.SelectedIndex];
                List<EdlDRO.AlfaBeta.cmDrugDosagePower> oEntities = oBrl.GetList(obj.DrugID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.PowerName).ThenBy(x => x.DosageName).ToList();
                foreach (EdlDRO.AlfaBeta.cmDrugDosagePower oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.DosageID,
                        Name = oEntity.PowerName.ToString(),
                        ValStr0 = oEntity.PowerName,
                        ValStr1 = oEntity.DosageName,
                        ValInt2 = oEntity.MUnitID,
                        ValStr2 = oEntity.MUnitName,
                        ValStr3 = oEntity.Power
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
            EdlDRO.dgProdInfDetail obj = (EdlDRO.dgProdInfDetail)dgParent.Items[dgParent.SelectedIndex];
            obj.Power = oEntity.ValStr3;
            obj.DosageName = oEntity.ValStr1;
            obj.MUnitID = oEntity.ValInt2;
            obj.MUnitName = oEntity.ValStr2;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }
    public class dgCboDosagePower : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboDosagePower));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlDRO.AlfaBeta.brDrugDosagePower oBrl = new BrlDRO.AlfaBeta.brDrugDosagePower();
            try
            {
                EdlDRO.dgProdInfDetail obj = (EdlDRO.dgProdInfDetail)dgParent.Items[dgParent.SelectedIndex];
                List<EdlDRO.AlfaBeta.cmDrugDosagePower> oEntities = oBrl.GetList(obj.DrugID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.DosageName).ThenBy(x => x.PowerName).ToList();
                foreach (EdlDRO.AlfaBeta.cmDrugDosagePower oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.DosageID,
                        Name = oEntity.DosageName.ToString(),
                        ValStr0 = oEntity.DosageName,
                        ValStr1 = oEntity.PowerName,
                        ValInt2 = oEntity.MUnitID,
                        ValStr2 = oEntity.MUnitName,
                        ValStr3 = oEntity.Power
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
            EdlDRO.dgProdInfDetail obj = (EdlDRO.dgProdInfDetail)dgParent.Items[dgParent.SelectedIndex];
            obj.Power = oEntity.ValStr3;
            obj.DosageName = oEntity.ValStr0;
            obj.MUnitID = oEntity.ValInt2;
            obj.MUnitName = oEntity.ValStr2;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }
}