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

namespace AppWPF
{
    public class ccCboPadMenu : Wpf256.CustomControls.ccLblComboBox
    {
        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
            if (val != null)
            {
                val.ValueChanged += Val_ValueChanged;
            }
        }
        #endregion

        #region val_ValueChanged
        private void Val_ValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
            if (val.SelectedIndex != -1)
            {
                RaiseEvent(new RoutedEventArgs(HandlerValueChangedEvent));
            }
        }
        #endregion

        #region GetList
        public override void GetList(object sender, RoutedEventArgs e)
        {
            BrlWPF.brPadMenu oBrl = new BrlWPF.brPadMenu();
            try
            {
                List<EdlWPF.enPadMenu> oEntities = oBrl.GetList();
                var SortedList = oEntities.OrderBy(x => x.Name).ToList();
                Wpf256.CustomControls.bcComboBox val = this.Template.FindName("cbo", this) as Wpf256.CustomControls.bcComboBox;
                if (val != null)
                {
                    foreach (EdlWPF.enPadMenu oEntity in SortedList)
                    {
                        val._oItems.Add(new Edl256.edComboBox()
                        {
                            IdInt = oEntity.PadID,
                            Name = oEntity.Name.ToString().ToUpper(),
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

    public class dgCboPadMenu : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            BrlWPF.brPadMenu oBrl = new BrlWPF.brPadMenu();
            try
            {
                List<EdlWPF.enPadMenu> oEntities = oBrl.GetList();
                var SortedList = oEntities.OrderBy(x => x.OrdNum).ToList();
                foreach (EdlWPF.enPadMenu oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdInt = oEntity.PadID,
                        Name = oEntity.Name.ToString().ToUpper(),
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

    public class dgCboAssemblyMenu : Wpf256.CustomControls.dgComboBox
    {
        #region GetList
        public override void GetList()
        {
            BrlWPF.brAssemblyMenu oBrl = new BrlWPF.brAssemblyMenu();
            try
            {
                List<EdlWPF.enAssemblyMenu> oEntities = oBrl.GetList();
                var SortedList = oEntities.OrderBy(x => x.AssemblyID).ToList();
                foreach (EdlWPF.enAssemblyMenu oEntity in SortedList)
                {
                    _oItems.Add(new Edl256.edComboBox()
                    {
                        IdStr= oEntity.Name.ToString(),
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
