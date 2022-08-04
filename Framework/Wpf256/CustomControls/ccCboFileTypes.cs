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

namespace Wpf256.CustomControls
{
    public class ccCboFileTypes : ccLblComboBox
    {
        public List<Edl256.edFileType> oFileTypes = new List<Edl256.edFileType>();

        public Edl256.edFileType oEntity = new Edl256.edFileType();

        #region ValueChanged
        public static readonly RoutedEvent RaiseValueChangedEvent = EventManager.RegisterRoutedEvent("RaiseValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccCboFileTypes));
        public event RoutedEventHandler RaiseValueChanged
        {
            add { AddHandler(RaiseValueChangedEvent, value); }
            remove { RemoveHandler(RaiseValueChangedEvent, value); }
        }

        public override void ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
            int EntityID = val.SelectedValue == null || val.SelectedIndex == -1 ? 0 : Convert.ToInt32(val.SelectedValue.ToString());
            oEntity = new Edl256.edFileType();
            foreach (var item in oFileTypes.Where(x => x.FileTypeID == EntityID))
            {
                oEntity = item;
                break;
            }
            RaiseEvent(new RoutedEventArgs(RaiseValueChangedEvent));
        }
        #endregion

        #region UpdList
        public void UpdList()
        {
            var SortedList = oFileTypes.OrderBy(x => x.Name).ToList();
            try
            {
                CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as CustomControls.bcComboBox;
                if (val != null)
                {
                    val._oItems.Clear();
                    foreach (Edl256.edFileType oEntity in SortedList)
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.FileTypeID,
                            Name = oEntity.Name.ToString()
                        });
                    }
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                }
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList();
        }
        #endregion
    }
}
