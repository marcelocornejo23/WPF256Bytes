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
    public class ccCboBatchs : Wpf256.CustomControls.ccLblComboMul
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlDRO.brBatchs oBrl = new BrlDRO.brBatchs();
            try
            {
                Wpf256.CustomControls.bcComboMul val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboMul;
                if (val != null)
                {
                    if (!String.IsNullOrEmpty(val.SearchText))
                    {
                        List<EdlDRO.enBatch> oEntities = oBrl.GetList(val.SearchText, val.SearchByID,
                            SearchParentID, Wpf256.bcApplication._UserLog);
                        foreach (EdlDRO.enBatch oEntity in oEntities.OrderBy(x => x.Batch))
                        {
                            val._oItems.Add(new Edl256.edComboBox()
                            {
                                IdInt = oEntity.BatchID,
                                Name = oEntity.Batch.ToString(),
                                Active = oEntity.Active,
                                ValStr0 = oEntity.BatchName.ToString(),
                                ValStr1 = Wpf256.BaseHelper.ConvertToDD_MM_YY(oEntity.VtoDate),
                                ValStr2 = oEntity.Description.ToString(),
                            });
                        }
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

    public class dgCboBatchs : Wpf256.CustomControls.dgComboMul
    {
        #region RaiseValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(dgCboBatchs));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }
        #endregion

        #region GetList
        public override void GetList()
        {
            BrlDRO.brBatchs oBrl = new BrlDRO.brBatchs();
            try
            {
                EdlDRO.dgProductDetail obj = (EdlDRO.dgProductDetail)dgParent.Items[dgParent.SelectedIndex];
                List<EdlDRO.enBatch> oEntities = oBrl.GetList(SearchText, SearchByID,
                            obj.ProductID, Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.Batch).ToList();
                foreach (EdlDRO.enBatch oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.BatchID,
                        Name = oEntity.Batch.ToString(),
                        Active = oEntity.Active,
                        ValStr0 = oEntity.BatchName.ToString(),
                        ValStr1 = Wpf256.BaseHelper.ConvertToDD_MM_YY(oEntity.VtoDate),
                        ValStr2 = oEntity.Description.ToString(),
                        ValStr3 = oEntity.ExpDate.ToString(),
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
            EdlDRO.dgProdStoDetail obj = (EdlDRO.dgProdStoDetail)dgParent.Items[dgParent.SelectedIndex];
            obj.Batch = oEntity.Name;
            obj.ExpDate = oEntity.ValStr3;
            obj.VtoDate = oEntity.ValDte0;
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion
    }
}
