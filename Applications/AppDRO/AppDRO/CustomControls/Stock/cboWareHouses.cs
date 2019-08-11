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
    public class ccCboWareHouses : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brWareHouses oBrl = new BrlDRO.brWareHouses();
            try
            {
                List<EdlDRO.enWareHouses> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enWareHouses oEntity in oEntities.OrderBy(x => x.OrdNum))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.WareHID,
                            Name = oEntity.Name.ToString(),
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
    }

    public class dgCboWareHouses : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboWareHouses));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            EdlDRO.cmDocsStock objParent = (EdlDRO.cmDocsStock)ucParent._oEntContext;
            EdlDRO.dgProdFulDetail obj = (EdlDRO.dgProdFulDetail)dgParent.Items[dgParent.SelectedIndex];
            BrlDRO.brWareHouses oBrl = new BrlDRO.brWareHouses();
            try
            {
                List<EdlDRO.enWareHouses> oEntities = oBrl.GetList(SearchText, SearchByID,
                            obj.StockID, obj.ProductID, obj.BatchID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.OrdNum).ToList();
                foreach (EdlDRO.enWareHouses oEntity in SortedList)
                {
                    bool IsValid = true;
                    switch(objParent.DocTyp)
                    {
                        case "AN":
                            if (oEntity.WareHID == 13) IsValid = false;
                            break;
                        case "AP":
                            if (oEntity.WareHID != 13) IsValid = false;
                            break;
                        case "OT":
                            if (oEntity.WareHID == 12) IsValid = false;
                            break;
                        case "OD":
                            if (oEntity.WareHID == 11) IsValid = false;
                            break;
                    }
                    if (IsValid)
                    {
                        _oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.WareHID,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.Name.ToString().Trim().PadRight(30, ' '),
                            ValStr1 = oEntity.QtyDisp.ToString().PadLeft(9, ' '),
                            ValInt0 = oEntity.QtyDisp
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
            EdlDRO.dgProdStoDetail obj = (EdlDRO.dgProdStoDetail)dgParent.Items[dgParent.SelectedIndex];
            obj.WareHName = oEntity.Name;
            obj.QtyDisp = oEntity.ValInt0;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }
}
