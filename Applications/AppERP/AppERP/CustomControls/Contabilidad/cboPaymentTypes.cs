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

namespace AppERP
{
    public class ccCboPaymentTypes : Wpf256.CustomControls.ccLblComboBox
    {
        #region UpdList
        public void UpdList(int EntityID, bool UpdList)
        {
            BrlERP.brPaymentTypes oBrl = new BrlERP.brPaymentTypes();
            try
            {
                List<EdlERP.enPaymentType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (EdlERP.enPaymentType oEntity in oEntities.OrderBy(x => x.PayTypeID))
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.PayTypeID,
                            Name = oEntity.Name.ToString(),
                        });
                    }
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                    if (UpdList)
                    {
                        val.UpdList();
                        if (EntityID != 0)
                        {
                            val.SelectedIndex = -1;
                            for (int i = 0; i < oEntities.Count; i++)
                            {
                                if (oEntities[i].PayTypeID == EntityID)
                                {
                                    val.SelectedIndex = i;
                                }
                            }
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

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList(0, false);
        }
        #endregion
    }
    public class dgCboPaymentTypes : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            BrlERP.brPaymentTypes oBrl = new BrlERP.brPaymentTypes();
            try
            {
                List<EdlERP.enPaymentType> oEntities = oBrl.GetList(Wpf256.bcApplication._UserLog);
                var SortedList = oEntities.OrderBy(x => x.PayTypeID).ToList();
                foreach (EdlERP.enPaymentType oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.PayTypeID,
                        Name = oEntity.Name.ToString(),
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
    }
}
