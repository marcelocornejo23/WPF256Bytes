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
using System.Windows.Media;

namespace Wpf256.CustomControls
{
    public class ccCboThemes : ccLblComboBox
    {
        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            Brl256.brThemes oBrl = new Brl256.brThemes();
            List<Edl256.edTheme> oEntities = oBrl.GetList();
            var SortedList = oEntities.OrderBy(x => x.Name).ToList();
            try
            {
                int items = -1;
                int index = 0;
                CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (Edl256.edTheme oEntity in SortedList)
                    {
                        items++;
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.ThemeID,
                            Name = oEntity.Name.ToString(),
                            ValStr0 = oEntity.Skin.ToString(),
                        });
                        string Theme = oEntity.Skin.ToString().Trim();
                        if (bcApplication._Theme == Theme)
                            index = items;
                    }
                    val.SelectedValuePath = "IdInt";
                    val.DisplayMemberPath = "Name";
                    val.SelectedIndex = index;
                    val.SelectionChanged += new SelectionChangedEventHandler(OnSelectionChanged);
                }
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            finally
            {
                oBrl = null;
            }
        }
        #endregion

        #region SelectionChanged
        private void OnSelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            string themeXamlFileName = @"";
            if (e.AddedItems.Count > 0)
            {
                Edl256.edComboBox selectedItem = (Edl256.edComboBox)e.AddedItems[0];
                Edl256.cmUser obj = (Edl256.cmUser)DataContext;
                obj.ThemeID = (int)selectedItem.IdInt;
                themeXamlFileName = (string)selectedItem.ValStr0.Trim();
                bcApplication._Theme = themeXamlFileName;
                ResourceDictionary skin = new ResourceDictionary();
                skin.Source = new Uri(@"/Wpf256;component/Themes/Skins/Skin" + themeXamlFileName + ".xaml", UriKind.Relative);
                Application.Current.Resources.MergedDictionaries[0] = skin;
                bcApplication._Theme = themeXamlFileName;
                ResourceDictionary them = new ResourceDictionary();
                them.Source = new Uri(@"/Wpf256;component/Themes/ThemeBase.xaml", UriKind.Relative);
                Application.Current.Resources.MergedDictionaries[1] = them;
                CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as CustomControls.bcComboBox;
                bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
                if (Win != null)
                {
                    Button btn = (Button)Win.Template.FindName("btnLoc", Win);
                    if (btn != null)
                    {
                        foreach (System.Windows.Shapes.Rectangle rec in ControlsHelper.FindVisualChildren< System.Windows.Shapes.Rectangle> (btn))
                        {
                            bcApplication.ReportHeaderBackground = rec.Fill;
                        }
                        foreach (System.Windows.Shapes.Path pat in ControlsHelper.FindVisualChildren<System.Windows.Shapes.Path>(btn))
                        {
                            bcApplication.ReportHeaderForeground = pat.Fill;
                        }
                    }
                }
                UserControl uc = ControlsHelper.FindParentUserControl(this);
                if(uc!=null)
                {
                    //labels en PanelSet
                    foreach (CustomControls.ccLblBase cc in ControlsHelper.FindVisualChildren<CustomControls.ccLblBase>(uc))
                    {
                        foreach (CustomControls.bcTextBlock lbl in ControlsHelper.FindVisualChildren<CustomControls.bcTextBlock>(cc))
                        {
                            if(lbl.Name=="lbl")
                            {
                                lbl.Foreground = cc.lblForeground;
                            }
                        }
                    }
                }
            }
        }
        #endregion
    }
}
