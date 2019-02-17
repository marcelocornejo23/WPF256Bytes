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
    public class ccCboScreenResolutions : ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList();
        }

        public void UpdList()
        {
            CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as CustomControls.bcComboBox;
            if (val != null)
            {
                foreach (Edl256.edScreenResolution oEntity in bcApplication.ScreenResolutions)
                {
                    val._oItems.Add(new Edl256.edComboBox()
                    {
                        IdStr = oEntity.Name.ToString(),
                        Name = oEntity.Name.ToString(),
                    });
                }
                val.SelectedValuePath = "IdStr";
                val.DisplayMemberPath = "Name";
                val.SelectedIndex = bcApplication.ScreenResolutionIndex;
                val.SelectionChanged += new SelectionChangedEventHandler(OnSelectionChanged);
            }
        }
        #endregion

        #region SelectionChanged
        private void OnSelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as CustomControls.bcComboBox;
            if (val != null)
            {
                bcApplication.ScreenResolutionIndex = val.SelectedIndex;
                bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
                ScreenHelper.SetWindowResolution(Win);
            }
        }
        #endregion
    }

    public class ccCboResolutions : ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            UpdList();
        }

        public void UpdList()
        {
            CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as CustomControls.bcComboBox;
            if (val != null)
            {
                foreach (Edl256.edScreenResolution oEntity in bcApplication.AllResolutions)
                {
                    val._oItems.Add(new Edl256.edComboBox()
                    {
                        IdStr = oEntity.Name.ToString(),
                        Name = oEntity.Name.ToString(),
                    });
                }
                val.SelectedValuePath = "IdStr";
                val.DisplayMemberPath = "Name";
            }
        }
        #endregion
    }
}
