using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf256.CustomControls
{
    public class ccLblListBox : ccLblBase
    {
        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            Grid grd = this.Template.FindName("grd", this) as Grid;
            if (grd != null)
            {
                if (Key == null & !cntVerticalOrientation)
                {
                    grd.Height = grd.Height - 20;
                }
            }
            bcListBox val = this.Template.FindName("lis", this) as bcListBox;
            if (val != null)
            {
                val.GetList += GetList;
                val.ValueChanged += ValueChanged;
                if (valBinding)
                {
                    Binding myBinding = new Binding();
                    myBinding.Path = new PropertyPath(this.Name);
                    myBinding.Mode = BindingMode.TwoWay;
                    myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                    myBinding.NotifyOnTargetUpdated = true;
                    BindingOperations.SetBinding(val, ComboBox.SelectedValueProperty, myBinding);
                }
                val.IsEnabled = cntIsEnabled;
                val.FontSize = valFontSize;
                val.Height = txtHeight;
                val.Width = valWidth;
                val.OriginalWidth = val.Width;
                val.OriginalFont = val.FontSize;
            }
        }

        public virtual void GetList(object sender, RoutedEventArgs e) { }
        public virtual void ValueChanged(object sender, RoutedEventArgs e) { }
        #endregion
    }

    public class ccLblListLis : ccLblBase
    {
        public int SelectedIndex = 0;
        public string SelectedValue = "";
        public string[] VarList;
        public static DependencyProperty ctrListProperty =
            DependencyProperty.Register("ctrList", typeof(string), typeof(ccLblListLis), new PropertyMetadata(""));
        public string ctrList
        {
            get { return ((string)base.GetValue(ctrListProperty)); }
            set { SetValue(ctrListProperty, value); }
        }
        public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent("ValueChanged", RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(ccLblListLis));
        public event RoutedEventHandler ValueChanged
        {
            add { AddHandler(ValueChangedEvent, value); }
            remove { RemoveHandler(ValueChangedEvent, value); }
        }

        #region OnApplyTemplate
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            Grid grd = this.Template.FindName("grd", this) as Grid;
            if (grd != null)
            {
                if (Key == null & !cntVerticalOrientation)
                {
                    grd.Height = grd.Height - 20;
                }
            }
            bcListBox val = this.Template.FindName("lis", this) as bcListBox;
            if (val != null)
            {
                if (valBinding)
                {
                    Binding myBinding = new Binding();
                    myBinding.Path = new PropertyPath(this.Name);
                    myBinding.Mode = BindingMode.TwoWay;
                    myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                    myBinding.NotifyOnTargetUpdated = true;
                    BindingOperations.SetBinding(val, ListBox.SelectedValueProperty, myBinding);
                    val.ValueChanged += Val_ValueChanged;
                }
                val.IsEnabled = cntIsEnabled;
                val.FontSize = valFontSize;
                val.Height = txtHeight;
                val.Width = valWidth;
                val.OriginalWidth = val.Width;
                val.OriginalFont = val.FontSize;
            }
            Loaded += OnLoaded;
        }

        private void Val_ValueChanged(object sender, RoutedEventArgs e)
        {
            bcListBox val = this.Template.FindName("lis", this) as bcListBox;
            SelectedIndex = val.SelectedIndex;
            if (val.SelectedValue != null)
            {
                SelectedValue = val.SelectedValue.ToString();
                RaiseEvent(new RoutedEventArgs(ValueChangedEvent));
            }
        }
        #endregion

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (ctrList.Length != 0)
            {
                GetList(ctrList.Split(','));
            }

        }
        #endregion

        #region GetList
        public void GetList(string[] list)
        {
            if (list != null)
            {
                CustomControls.bcListBox lis = this.Template.FindName("lis", this) as CustomControls.bcListBox;
                if (lis != null)
                {
                    lis.Items.Clear();
                    for (int i = 0; i < list.Length; i++)
                    {
                        if (!string.IsNullOrEmpty(list[i]))
                        {
                            Edl256.edComboBox oEntity = new Edl256.edComboBox();
                            oEntity.IdInt = i+1;
                            oEntity.Name = list[i];
                            lis.Items.Add(oEntity);
                        }
                        else break;
                    }
                    lis.SelectedValuePath = "IdInt";
                    lis.DisplayMemberPath = "Name";
                    lis.SelectedIndex = 0;
                }
            }
        }
        #endregion
    }
}
