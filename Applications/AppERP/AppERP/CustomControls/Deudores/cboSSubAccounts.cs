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
    public class ccCboSSubAccounts : Wpf256.CustomControls.ccLblComboBox
    {
        List<EdlERP.Deudores.cmSubAccount> oEntities;
        public EdlERP.Deudores.cmSubAccount oEntity = new EdlERP.Deudores.cmSubAccount();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboSSubAccounts));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }

        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
            string EntityID = val.SelectedValue == null || val.SelectedIndex == -1 ? "" :val.SelectedValue.ToString();
            //if (String.IsNullOrEmpty(EntityID))
            //    oEntity = new EdlERP.Deudores.cmSubAccount();
            //else
            //    oEntity = oEntities.Where(x => x.ID == EntityID).Single();
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region UpdList
        public void UpdList(int EntityID, bool UpdList)
        {
            BrlERP.Deudores.brSubAccounts oBrl = new BrlERP.Deudores.brSubAccounts();
            try
            {
                oEntities = oBrl.GetList(EntityID, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    //foreach (EdlERP.Deudores.cmSubAccount oEntity in oEntities.OrderBy(x => x.Name))
                    //{
                    //    val._oItems.Add(new Edl256.edComboBox()
                    //    {
                    //        IdStr = oEntity.ID,
                    //        Name = oEntity.Name.ToString(),
                    //        ValInt0=oEntity.CustPayID,
                    //        ValInt1=oEntity.CustInvID,
                    //        ValInt2=oEntity.InvTypeID
                    //    });
                    //}
                    //val.SelectedValuePath = "IdStr";
                    //val.DisplayMemberPath = "Name";
                    //if (UpdList)
                    //{
                    //    val.UpdList();
                    //    val.SelectedIndex = val._oItems.Count == 1 ? val.FirstItem : -1;
                    //}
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
}
