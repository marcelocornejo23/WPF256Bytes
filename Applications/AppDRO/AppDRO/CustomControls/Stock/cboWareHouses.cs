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
    public class ccCboWarehouses : Wpf256.CustomControls.ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brWarehouses oBrl = new BrlDRO.brWarehouses();
            try
            {
                List<EdlDRO.enWarehouses> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlDRO.enWarehouses oEntity in oEntities.OrderBy(x => x.OrdNum))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.WarehID,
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

    public class dgCboWarehouses : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboWarehouses));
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
            BrlDRO.brWarehouses oBrl = new BrlDRO.brWarehouses();
            try
            {
                string warehname = "";
                int qtydisp = 0;
                List<EdlDRO.enWarehouses> oEntities = oBrl.GetList(SearchText, SearchByID,
                            obj.StockID, obj.ProductID, obj.BatchID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.OrdNum).ToList();
                foreach (EdlDRO.enWarehouses oEntity in SortedList)
                {
                    bool IsValid = true;
                    switch(objParent.DocTyp)
                    {
                        case "AN":
                            if (oEntity.WarehID == 13) IsValid = false;
                            break;
                        case "AP":
                            if (oEntity.WarehID != 13) IsValid = false;
                            break;
                        case "OT":
                            if (oEntity.WarehID == 12) IsValid = false;
                            break;
                        case "OD":
                            if (oEntity.WarehID == 11) IsValid = false;
                            break;
                    }
                    if (IsValid)
                    {
                        _oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.WarehID,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.Name.ToString().Trim().PadRight(30, ' '),
                            ValStr1 = oEntity.QtyDisp.ToString().PadLeft(9, ' '),
                            ValInt0 = oEntity.QtyDisp
                        });
                        warehname = oEntity.Name;
                        qtydisp = oEntity.QtyDisp;
                    }
                }
                //if(oEntities.Count==1)
                //{
                //    EdlDRO.dgProdStoDetail objx = (EdlDRO.dgProdStoDetail)dgParent.Items[dgParent.SelectedIndex];
                //    objx.WarehName = warehname;
                //    objx.QtyDisp = qtydisp;
                //}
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
            obj.WarehName = oEntity.Name;
            obj.QtyDisp = oEntity.ValInt0;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }
}
