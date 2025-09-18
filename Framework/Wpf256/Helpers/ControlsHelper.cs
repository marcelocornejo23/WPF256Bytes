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
using System.Collections;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Globalization;
using System.IO;
using Wpf256.CustomControls;

namespace Wpf256
{
    public class ControlsHelper
    {
        #region releaseObject
        public static void releaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
            finally
            {
                obj = null;
                GC.Collect();
            }
        }
        #endregion

        #region FindVisualChildren
        // Solo busca controles visibles
        public static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }
        #endregion

        #region FindVisualChild
        public static T FindVisualChild<T>(DependencyObject current) where T : DependencyObject
        {
            if (current == null) return null;
            int childrenCount = VisualTreeHelper.GetChildrenCount(current);
            for (int i = 0; i < childrenCount; i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(current, i);
                if (child is T) return (T)child;
                T result = FindVisualChild<T>(child);
                if (result != null) return result;
            }
            return null;
        }
        #endregion

        #region FindLogicalChildren
        // Encuentra controles en un arbol sean o no visibles, en TabControls hay que utilizar este metodo si
        // se utiliza FindVisualChildren solo encuentra los controles del TabItem visible
        public static IEnumerable<T> FindLogicalChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                foreach (object rawChild in LogicalTreeHelper.GetChildren(depObj))
                {
                    if (rawChild is DependencyObject)
                    {
                        DependencyObject child = (DependencyObject)rawChild;
                        if (child is T)
                        {
                            yield return (T)child;
                        }

                        foreach (T childOfChild in FindLogicalChildren<T>(child))
                        {
                            yield return childOfChild;
                        }
                    }
                }
            }
        }
        #endregion

        #region FindParentWindow
        public static Window FindParentWindow(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            Window parentWindow = parent as Window;
            if (parentWindow != null)
                return parentWindow;
            else
                return FindParentWindow(parent);
        }
        #endregion

        #region FindParentUserControl
        public static UserControl FindParentUserControl(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            UserControl parentUserControl = parent as UserControl;
            if (parentUserControl != null)
                return parentUserControl;
            else
                return FindParentUserControl(parent);
        }
        #endregion

        #region FindParentTouchMenu
        public static CustomControls.TouchMenu FindParentTouchMenu(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            CustomControls.TouchMenu parentTouchMenu = parent as CustomControls.TouchMenu;
            if (parentTouchMenu != null)
                return parentTouchMenu;
            else
                return FindParentTouchMenu(parent);
        }
        #endregion

        #region FindParentcnChildForm
        public static cnChildForm FindParentcnChildForm(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            cnChildForm parentUserControl = parent as cnChildForm;
            if (parentUserControl != null)
                return parentUserControl;
            else
                return FindParentcnChildForm(parent);
        }
        #endregion

        #region FindParentChildWindow
        public static bcChildWindow FindParentChildWindow(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            bcChildWindow parentUserControl = parent as bcChildWindow;
            if (parentUserControl != null)
                return parentUserControl;
            else
                return FindParentChildWindow(parent);
        }
        #endregion

        #region FindParentcnChildToolBar
        public static cnChildToolBar FindParentcnChildToolBar(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            cnChildToolBar parentUserControl = parent as cnChildToolBar;
            if (parentUserControl != null)
                return parentUserControl;
            else
                return FindParentcnChildToolBar(parent);
        }
        #endregion

        #region FindParentcnINPC
        public static cnINPC FindParentcnINPC(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            cnINPC parentUserControl = parent as cnINPC;
            if (parentUserControl != null)
                return parentUserControl;
            else
                return FindParentcnINPC(parent);
        }
        #endregion

        #region FindParentcnRegs
        public static cnRegs FindParentcnRegs(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            cnRegs parentUserControl = parent as cnRegs;
            if (parentUserControl != null)
                return parentUserControl;
            else
                return FindParentcnRegs(parent);
        }
        #endregion

        #region FindParentccLblBase
        public static CustomControls.ccLblBase FindParentccLblBase(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            CustomControls.ccLblBase parentUserControl = parent as CustomControls.ccLblBase;
            if (parentUserControl != null)
                return parentUserControl;
            else
                return FindParentccLblBase(parent);
        }
        #endregion

        #region FindParentccLblTextBox
        public static CustomControls.ccLblTextBox FindParentccLblTextBox(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            CustomControls.ccLblTextBox parentUserControl = parent as CustomControls.ccLblTextBox;
            if (parentUserControl != null)
                return parentUserControl;
            else
                return FindParentccLblTextBox(parent);
        }
        #endregion

        #region FindParentccLblTextSearch
        public static CustomControls.ccLblTextSearch FindParentccLblTextSearch(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            CustomControls.ccLblTextSearch parentUserControl = parent as CustomControls.ccLblTextSearch;
            if (parentUserControl != null)
                return parentUserControl;
            else
                return FindParentccLblTextSearch(parent);
        }
        #endregion

        #region FindParentccLblDatePicker
        public static CustomControls.ccLblDatePicker FindParentccLblDatePicker(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            CustomControls.ccLblDatePicker parentUserControl = parent as CustomControls.ccLblDatePicker;
            if (parentUserControl != null)
                return parentUserControl;
            else
                return FindParentccLblDatePicker(parent);
        }
        #endregion

        #region FindParentdgDatePicker
        public static CustomControls.dgDatePicker FindParentdgDatePicker(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            CustomControls.dgDatePicker parentUserControl = parent as CustomControls.dgDatePicker;
            if (parentUserControl != null)
                return parentUserControl;
            else
                return FindParentdgDatePicker(parent);
        }
        #endregion

        #region FindParentbcDataGrid
        public static CustomControls.bcDataGrid FindParentbcDataGrid(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            CustomControls.bcDataGrid parentUserControl = parent as CustomControls.bcDataGrid;
            if (parentUserControl != null)
                return parentUserControl;
            else
                return FindParentbcDataGrid(parent);
        }
        #endregion

        #region FindParentStackPanel
        public static StackPanel FindParentStackPanel(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            StackPanel parentControl = parent as StackPanel;
            if (parentControl != null)
                return parentControl;
            else
                return FindParentStackPanel(parent);
        }
        #endregion

        #region FindParentccPopupExpander
        public static CustomControls.ccPopupExpander FindParentccPopupExpander(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            CustomControls.ccPopupExpander parentControl = parent as CustomControls.ccPopupExpander;
            if (parentControl != null)
                return parentControl;
            else
                return FindParentccPopupExpander(parent);
        }
        #endregion

        #region FindParentucPopup
        public static ucPopup FindParentucPopup(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            ucPopup parentControl = parent as ucPopup;
            if (parentControl != null)
                return parentControl;
            else
                return FindParentucPopup(parent);
        }
        #endregion

        #region FindParentcnPopup
        public static cnPopup FindParentcnPopup(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            cnPopup parentControl = parent as cnPopup;
            if (parentControl != null)
                return parentControl;
            else
                return FindParentcnPopup(parent);
        }
        #endregion

        #region FindParentcnDocBas
        public static cnDocBas FindParentcnDocBas(DependencyObject child)
        {
            DependencyObject parent = VisualTreeHelper.GetParent(child);
            if (parent == null) return null;
            cnDocBas parentUserControl = parent as cnDocBas;
            if (parentUserControl != null)
                return parentUserControl;
            else
                return FindParentcnDocBas(parent);
        }
        #endregion

        #region FindParent
        public static T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parentObject = VisualTreeHelper.GetParent(child);

            if (parentObject == null) return null;

            T parent = parentObject as T;
            if (parent != null)
                return parent;
            else
                return FindParent<T>(parentObject);
        }
        #endregion


        #region GetCtrlTextAlignment
        public static TextAlignment GetCtrlTextAlignment(string TextAlignmentName)
        {
            TextAlignment RetVal;
            switch (TextAlignmentName.ToString().ToLower())
            {
                case "justify":
                    RetVal = TextAlignment.Justify;
                    break;
                case "center":
                    RetVal = TextAlignment.Center;
                    break;
                case "right":
                    RetVal = TextAlignment.Right;
                    break;
                default:
                    RetVal = TextAlignment.Left;
                    break;
            }
            return RetVal;
        }
        #endregion

        #region GetCtrlCharacterCasing
        public static CharacterCasing GetCtrlCharacterCasing(string CharacterCasingName)
        {
            CharacterCasing RetVal;
            switch (CharacterCasingName.ToString().ToLower())
            {
                case "lower":
                    RetVal = CharacterCasing.Lower;
                    break;
                case "upper":
                    RetVal = CharacterCasing.Upper;
                    break;
                default:
                    RetVal = CharacterCasing.Normal;
                    break;
            }
            return RetVal;
        }
        #endregion

        #region GetCtrlBrushes
        public static Brush GetCtrlBrushes(string BrushName)
        {
            Brush RetVal = (SolidColorBrush)new BrushConverter().ConvertFromString(BrushName);
            return RetVal;
        }
        #endregion

        #region GetCtrlFontStyle
        public static FontStyle GetCtrlFontStyle(string FontStyleName)
        {
            FontStyle RetVal;
            switch (FontStyleName.ToString().ToLower())
            {
                case "normal":
                    RetVal = FontStyles.Normal;
                    break;
                case "oblique":
                    RetVal = FontStyles.Oblique;
                    break;
                default:
                    RetVal = FontStyles.Italic;
                    break;
            }
            return RetVal;
        }
        #endregion

        #region GetFontSizeDefault
        public static double GetCtrlFontSizeDefault(double FontSize)
        {
            double RetVal = 11.0;
            if (FontSize > 0) RetVal = FontSize;
            return RetVal;
        }
        #endregion

        #region GetCtrlTextDataType
        public static CustomControls.TextDataType GetCtrlTextDataType(string TextDataTypeName)
        {
            CustomControls.TextDataType RetVal;
            switch (TextDataTypeName.ToString().ToLower())
            {
                case "numeric":
                    RetVal = CustomControls.TextDataType.Numeric;
                    break;
                default:
                    RetVal = CustomControls.TextDataType.Character;
                    break;
            }
            return RetVal;
        }
        #endregion

        #region IsMenuEnabled
        public static bool IsMenuEnabled(string MenuName)
        {
            bool RetVal = false;
            int sep1 = MenuName.IndexOf("_");
            int sep2 = MenuName.LastIndexOf("_");
            string Assembly = MenuName.Substring(0, sep1);
            string ParentControl = MenuName.Substring(sep1 + 1, sep2 - sep1 - 1);
            string UserControl = MenuName.Substring(sep2 + 1);
            Type ctrl = null;
            Type type = null;
            if (ParentControl == "None")
            {
                type = Type.GetType(Assembly + "." + UserControl + "," + Assembly);
                if (type != null)
                    RetVal = true;
            }
            else
            {
                type = Type.GetType("Wpf256." + ParentControl + ",Wpf256");
                ctrl = Type.GetType(Assembly + "." + UserControl + "," + Assembly);
                if (type != null & ctrl != null)
                    RetVal = true;
            }
            return RetVal;
        }
        #endregion


        #region ReSizeContainer
        /// <summary>
        /// Se utiliza para redimensionar controles contenidos en un Grid visible
        /// </summary>
        /// <param name="ctrContainer"></param>
        /// <param name="sFactor"></param>
        public static void ResizeContainer(Grid ctrContainer, double sFactor)
        {
            foreach (FrameworkElement fe in ControlsHelper.FindVisualChildren<FrameworkElement>(ctrContainer))
            {
                ResizeControl(fe, sFactor);
            }
        }
        /// <summary>
        /// Se utiliza para redimensionar controles contenidos en un Grid visible
        /// Se aplica a controles basicos (ccButton, ccDataGrid, ccProgressBar)
        /// y tambien a controles compuestos derivados de la clase ccLblBase
        /// </summary>
        /// <param name="fe"></param>
        /// <param name="sFactor"></param>
        private static void ResizeControl(FrameworkElement fe, double sFactor)
        {
            switch (fe.GetType().ToString())
            {
                case "Wpf256.dgFlyout":
                    fe.Height = fe.ActualHeight * sFactor;
                    fe.Width = fe.ActualWidth * sFactor;
                    break;
                case "Wpf256.ucFlyout":
                    fe.Height = fe.ActualHeight * sFactor;
                    fe.Width = fe.ActualWidth * sFactor;
                    break;
                case "Wpf256.CustomControls.bcTabItem":
                    fe.Height = fe.ActualHeight * sFactor;
                    fe.Width = fe.ActualWidth * sFactor;
                    break;
                case "Wpf256.CustomControls.ccButton":
                    ResizeBasControl(fe, sFactor, ((CustomControls.ccButton)fe).OriginalWidth, ((CustomControls.ccButton)fe).OriginalLeft);
                    break;
                case "Wpf256.CustomControls.ccDataGrid":
                    ResizeBasControl(fe, sFactor, ((CustomControls.ccDataGrid)fe).OriginalWidth, ((CustomControls.ccDataGrid)fe).OriginalLeft);
                    break;
                case "Wpf256.CustomControls.ceDataGrid":
                    ResizeBasControl(fe, sFactor, ((CustomControls.ceDataGrid)fe).OriginalWidth, ((CustomControls.ceDataGrid)fe).OriginalLeft);
                    break;
                case "Wpf256.CustomControls.ccProgressBar":
                    ResizeBasControl(fe, sFactor, ((CustomControls.ccProgressBar)fe).OriginalWidth, ((CustomControls.ccProgressBar)fe).OriginalLeft);
                    break;
                default:
                    if (fe is CustomControls.ccBase)
                    {
                        foreach (FrameworkElement cc in ControlsHelper.FindVisualChildren<FrameworkElement>(fe))
                        {
                            if (cc.ActualHeight != 0 & cc.Height != 0)
                            {
                                cc.Height = cc.ActualHeight * sFactor;
                            }
                            if (cc.ActualWidth != 0 & cc.Width != 0)
                            {
                                cc.Width = cc.ActualWidth * sFactor;
                            }
                        }
                        if (fe.Margin.Left != double.NaN)
                        {
                            fe.Margin = new Thickness(fe.Margin.Left * sFactor,
                                fe.Margin.Top, fe.Margin.Right, fe.Margin.Bottom);
                        }
                    }
                    break;
            }
        }
        /// <summary>
        /// Se utiliza para redimensionar controles contenidos dentro de un dockpanel no visible 
        /// </summary>
        /// <param name="ctrContainer"></param>
        /// <param name="sChange"></param>
        public static void ResizeContainer(DockPanel ctrContainer, double sChange)
        {
            foreach (FrameworkElement fe in ControlsHelper.FindVisualChildren<FrameworkElement>(ctrContainer))
            {
                switch (fe.GetType().ToString())
                {
                    case "Wpf256.CustomControls.ccButton":
                        ResizeBasControl(fe, sChange, ((CustomControls.ccButton)fe).OriginalWidth, ((CustomControls.ccButton)fe).OriginalFont, ((CustomControls.ccButton)fe).OriginalLeft);
                        break;
                    case "Wpf256.CustomControls.ccDataGrid":
                        CustomControls.ccDataGrid dtg = (CustomControls.ccDataGrid)fe;
                        double dtgSChange = dtg.ActualWidth / dtg.OriginalWidth;
                        /// PARA QUE NO LO HAGA MAS DE UNA VEZ
                        if (sChange != dtgSChange)
                        {
                            ResizeBasControl(fe, sChange, ((CustomControls.ccDataGrid)fe).OriginalWidth, ((CustomControls.ccDataGrid)fe).OriginalFont, ((CustomControls.ccDataGrid)fe).OriginalLeft);
                        }
                        break;
                    case "Wpf256.CustomControls.ceDataGrid":
                        CustomControls.ceDataGrid dte = (CustomControls.ceDataGrid)fe;
                        double dteSChange = dte.ActualWidth / dte.OriginalWidth;
                        /// PARA QUE NO LO HAGA MAS DE UNA VEZ
                        if (sChange != dteSChange)
                        {
                            ResizeBasControl(fe, sChange, ((CustomControls.ceDataGrid)fe).OriginalWidth, ((CustomControls.ceDataGrid)fe).OriginalFont, ((CustomControls.ceDataGrid)fe).OriginalLeft);
                        }
                        break;
                    case "Wpf256.CustomControls.ccProgressBar":
                        ResizeBasControl(fe, sChange, ((CustomControls.ccProgressBar)fe).OriginalWidth, ((CustomControls.ccProgressBar)fe).OriginalFont, ((CustomControls.ccProgressBar)fe).OriginalLeft);
                        break;
                    default:
                        if (fe is CustomControls.ccLblBase) ResizeLblControl((CustomControls.ccLblBase)fe, sChange);
                        break;
                }
            }
        }
        /// <summary>
        /// Se utiliza para redimensionar controles contenidos dentro de un Grid visible
        /// Se aplica a controles basicos (ccButton, ccDataGrid, ccProgressBar)
        /// </summary>
        /// <param name="fe"></param>
        /// <param name="sFactor"></param>
        public static void ResizeBasControl(FrameworkElement fe, double sFactor, double OriginalWidth, double OriginalLeft)
        {
            if (fe.ActualHeight != 0)
            {
                fe.Height = fe.ActualHeight * sFactor;
                fe.Width = fe.ActualWidth * sFactor;
                if (fe.Margin.Left != double.NaN & OriginalLeft != 0 & fe.Margin.Left != 0)
                {
                    double sChange = fe.Width / OriginalWidth;
                    double sLeftFactor = OriginalLeft * sChange / fe.Margin.Left;
                    fe.Margin = new Thickness(fe.Margin.Left * sLeftFactor,
                        fe.Margin.Top, fe.Margin.Right, fe.Margin.Bottom);
                }
            }
        }
        /// <summary>
        /// Se utiliza para redimensionar controles contenidos dentro de un dockpanel no visible 
        /// Se aplica a controles basicos (ccButton, ccDataGrid, ccProgressBar)
        /// </summary>
        /// <param name="fe"></param>
        /// <param name="sChange"></param>
        /// <param name="OriginalWidth"></param>
        /// <param name="OriginalFont"></param>
        /// <param name="OriginalLeft"></param>
        private static void ResizeBasControl(FrameworkElement fe, double sChange, double OriginalWidth, double OriginalFont, double OriginalLeft)
        {
            double sFactor = 1;
            if (OriginalWidth != 0 & fe.ActualWidth != 0)
            {
                double OriginalSize = OriginalWidth;
                double ActualSize = fe.ActualWidth;
                double ChangeSize = OriginalSize * sChange;
                sFactor = ChangeSize / ActualSize;
            }
            fe.Height = fe.ActualHeight * sFactor;
            fe.Width = fe.ActualWidth * sFactor;
            if (fe.Margin.Left != double.NaN & OriginalLeft != 0 & fe.Margin.Left != 0)
            {
                double sLeftFactor = OriginalLeft * sChange / fe.Margin.Left;
                fe.Margin = new Thickness(fe.Margin.Left * sLeftFactor,
                    fe.Margin.Top, fe.Margin.Right, fe.Margin.Bottom);
            }
        }
        /// <summary>
        ///  Se utiliza para redimensionar controles contenidos dentro de un dockpanel no visible 
        ///  Se aplica a controles compuestos derivados de la clase ccLblbBase
        /// </summary>
        /// <param name="fe"></param>
        /// <param name="sChange"></param>
        private static void ResizeLblControl(CustomControls.ccLblBase fe, double sChange)
        {
            double sFactor = 1;
            if (fe.OriginalHeight != 0 & fe.ActualHeight != 0)
            {
                double OriginalSize = fe.OriginalHeight;
                double ActualSize = fe.ActualHeight;
                double ChangeSize = OriginalSize * sChange;
                sFactor = ChangeSize / ActualSize;
            }
            Vector offset = VisualTreeHelper.GetOffset(fe);
            foreach (FrameworkElement cc in ControlsHelper.FindVisualChildren<FrameworkElement>(fe))
            {
                if (cc.ActualHeight != 0)
                {
                    //if (cc is ContentPresenter) { }else{ relacioonado con combobox
                    cc.Height = cc.ActualHeight * sFactor;
                    cc.Width = cc.ActualWidth * sFactor;
                }
            }
            if (fe.Margin.Left != double.NaN & fe.OriginalLeft != 0 & fe.Margin.Left != 0)
            {
                double sLeftFactor = fe.OriginalLeft * sChange / fe.Margin.Left;
                fe.Margin = new Thickness(fe.Margin.Left * sLeftFactor,
                    fe.Margin.Top, fe.Margin.Right, fe.Margin.Bottom);
            }
        }
        #endregion


        #region GetVisualChild
        public static T GetVisualChild<T>(Visual parent) where T : Visual
        {
            T child = default(T);
            int numVisuals = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < numVisuals; i++)
            {
                Visual v = (Visual)VisualTreeHelper.GetChild(parent, i);
                child = v as T;
                if (child == null)
                {
                    child = GetVisualChild<T>(v);
                }
                if (child != null)
                {
                    break;
                }
            }
            return child;
        }
        #endregion

        #region PressKey
        public static void PressKey(Key key)
        {
            KeyEventArgs args = new KeyEventArgs(Keyboard.PrimaryDevice, Keyboard.PrimaryDevice.ActiveSource, 0, key);
            args.RoutedEvent = Keyboard.KeyDownEvent;
            InputManager.Current.ProcessInput(args);
        }
        #endregion

        #region SendKey
        public static void SendKey(Key key)
        {
            try
            {
                if (Keyboard.PrimaryDevice != null)
                {
                    if (Keyboard.PrimaryDevice.ActiveSource != null)
                    {
                        var e = new KeyEventArgs(Keyboard.PrimaryDevice, Keyboard.PrimaryDevice.ActiveSource, 0, key)
                        {
                            RoutedEvent = Keyboard.KeyDownEvent
                        };
                        InputManager.Current.ProcessInput(e);
                    }
                }
            }
            catch { }
        }
        #endregion

        #region IsValid
        public static bool IsValid(DependencyObject parent)
        {
            if (Validation.GetHasError(parent))
                return false;

            // Validate all the bindings on the children
            for (int i = 0; i != VisualTreeHelper.GetChildrenCount(parent); ++i)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);
                if (!IsValid(child)) { return false; }
            }

            return true;
        }
        //public static bool IsValid(DependencyObject parent)
        //{
        //    // Validate all the bindings on the parent
        //    bool valid = true;
        //    LocalValueEnumerator localValues = parent.GetLocalValueEnumerator();
        //    while (localValues.MoveNext())
        //    {
        //        LocalValueEntry entry = localValues.Current;
        //        if (BindingOperations.IsDataBound(parent, entry.Property))
        //        {
        //            Binding binding = BindingOperations.GetBinding(parent, entry.Property);
        //            foreach (ValidationRule rule in binding.ValidationRules)
        //            {
        //                ValidationResult result = rule.Validate(parent.GetValue(entry.Property), null);
        //                if (!result.IsValid)
        //                {
        //                    BindingExpression expression = BindingOperations.GetBindingExpression(parent, entry.Property);
        //                    System.Windows.Controls.Validation.MarkInvalid(expression, new ValidationError(rule, expression, result.ErrorContent, null));
        //                    valid = false;
        //                }
        //            }
        //        }
        //    }

        //    // Validate all the bindings on the children
        //    for (int i = 0; i != VisualTreeHelper.GetChildrenCount(parent); ++i)
        //    {
        //        DependencyObject child = VisualTreeHelper.GetChild(parent, i);
        //        if (!IsValid(child)) { valid = false; }
        //    }

        //    return valid;
        //}
        #endregion

        #region SetCtrlEnabled
        public static void SetCtrEnabled(Wpf256.Forms.Action FormAction, bool ctrlsEnabled, Wpf256.CustomControls.ccLblBase ctrl, int ctrEn)
        {
            ctrl.SetLblForeground(ctrl.lblForeground);
            string tooltip = null;
            string ctrlname = ctrl.Name.ToLower();
            bool ctrlEnabled = ctrlsEnabled;
            ctrl.FormAction = FormAction;
            bool ChgEnabled = false;
            if (ctrlsEnabled)
            {
                tooltip = "";
                switch(FormAction)
                {
                    case Forms.Action.Insert:
                    case Forms.Action.Update:
                        ctrlEnabled = !ctrl.cntIsReadOnly;
                        if (ctrl.cntIsRequired)
                        {
                            ctrl.SetLblForeground(Brushes.Red);
                            tooltip = "Este Campo es Obligatorio";
                        }
                        break;
                    case Forms.Action.Search:
                        if(!String.IsNullOrEmpty(ctrl.RangeSelector))
                        {
                            ctrl.SetLblForeground(Brushes.Blue);
                            tooltip = "En las Busquedas este Campo Permite Ingresar un Rango de Valores, acceda presionado el Boton Derecho del Mouse";
                        }
                        break;
                }
                if (!String.IsNullOrEmpty(ctrl.cntTipNote))
                {
                    if (tooltip.Length > 0)
                        tooltip = tooltip + Environment.NewLine;
                    tooltip = tooltip + ctrl.cntTipNote;
                }
                if (ctrl is Wpf256.CustomControls.ccLblTextBox || ctrl is Wpf256.CustomControls.ccLblMaskedTextBox || ctrl is Wpf256.CustomControls.ccLblMaskTextBox)
                {
                    int txtMaxLength = ((Wpf256.CustomControls.ccLblBase)ctrl).txtMaxLength;
                    if (txtMaxLength > 0)
                    {
                        string datatype = ((Wpf256.CustomControls.ccLblBase)ctrl).txtDataType.ToString();
                        if (datatype.ToLower() == "character") datatype = "Carácteres";
                        else datatype = "Dígitos";
                        if (tooltip.Length > 0)
                            tooltip = tooltip + Environment.NewLine;
                        tooltip = tooltip + "Longitud Maxima: " + txtMaxLength.ToString() + " " + datatype;
                    }
                    switch (((Wpf256.CustomControls.ccLblBase)ctrl).txtCharacterCasing)
                    {
                        case CharacterCasing.Lower:
                            if (tooltip.Length > 0)
                                tooltip = tooltip + Environment.NewLine;
                            tooltip = tooltip + "El texto ingresado sera formateado a Minusculas";
                            break;
                        case CharacterCasing.Upper:
                            if (tooltip.Length > 0)
                                tooltip = tooltip + Environment.NewLine;
                            tooltip = tooltip + "El texto ingresado sera formateado a Mayusculas";
                            break;
                    }
                    ctrl.ChgEnabled = false;
                    ctrl.IsEnabled = ctrlEnabled;
                    if(ctrl.CtrEnabled & !ctrl.ChgEnabled)
                    {
                        //DisNum en SOrders no tomaba el cambio en IsEnabled y no cambiaba txtStringFormat
                        Wpf256.CustomControls.ccLblTextBox var = (Wpf256.CustomControls.ccLblTextBox)ctrl;
                        if(var!=null)
                        {
                            var.IsEnabledChg();
                        }
                    }
                    ChgEnabled = true;
                }
                if (tooltip.Length == 0)
                    tooltip = null;
            }
            if(!ChgEnabled)
                ctrl.IsEnabled = ctrlEnabled;
            ctrl.ToolTip = string.IsNullOrEmpty(tooltip) ? null : tooltip;
            if (ctrlEnabled == true & ctrEn == 1)
                ctrl.Focus();
        }
        #endregion

        #region ImageSourceForImageControl
        public static System.Windows.Media.ImageSource ImageSourceForImageControl(System.Drawing.Bitmap bitmap)
        {
            using (MemoryStream memory = new MemoryStream())
            {
                bitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Bmp);
                memory.Position = 0;
                System.Windows.Media.Imaging.BitmapImage bitmapimage = new System.Windows.Media.Imaging.BitmapImage();
                bitmapimage.BeginInit();
                bitmapimage.StreamSource = memory;
                bitmapimage.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                bitmapimage.EndInit();
                return bitmapimage;
            }
        }
        #endregion

        #region GenQRBitmap
        public static System.Drawing.Bitmap GenQRBitmap(string QRText)
        {
            if (String.IsNullOrWhiteSpace(QRText)) QRText = "";
            QRCoder.QRCodeGenerator qrGenerator = new QRCoder.QRCodeGenerator();
            QRCoder.QRCodeData qrData = qrGenerator.CreateQrCode(QRText, QRCoder.QRCodeGenerator.ECCLevel.H);
            QRCoder.QRCode qrCode = new QRCoder.QRCode(qrData);
            System.Drawing.Bitmap qrBitmap = qrCode.GetGraphic(8, System.Drawing.Color.Black, System.Drawing.Color.White, false);
            return qrBitmap;
        }
        #endregion
    }

    #region ChildControls
    public class ChildControls
    {
        private List<object> lstChildren;

        public List<object> GetChildren(Visual p_vParent, int p_nLevel)
        {
            if (p_vParent == null)
            {
                throw new ArgumentNullException("Element {0} is null!", p_vParent.ToString());
            }

            this.lstChildren = new List<object>();

            this.GetChildControls(p_vParent, p_nLevel);

            return this.lstChildren;

        }

        private void GetChildControls(Visual p_vParent, int p_nLevel)
        {
            int nChildCount = VisualTreeHelper.GetChildrenCount(p_vParent);

            for (int i = 0; i <= nChildCount - 1; i++)
            {
                Visual v = (Visual)VisualTreeHelper.GetChild(p_vParent, i);

                lstChildren.Add((object)v);

                if (VisualTreeHelper.GetChildrenCount(v) > 0)
                {
                    GetChildControls(v, p_nLevel + 1);
                }
            }
        }
    }
    #endregion

    #region ImageHelper
    public class ImageHelper
    {
        public static BitmapImage BitmapToImageSource(System.Drawing.Bitmap bitmap)
        {
            using (System.IO.MemoryStream memory = new System.IO.MemoryStream())
            {
                // ImageFormat.Png permite que las imagenes mantengan el fondo transparente
                bitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Png);
                memory.Position = 0;
                BitmapImage bitmapimage = new BitmapImage();
                bitmapimage.BeginInit();
                bitmapimage.StreamSource = memory;
                bitmapimage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapimage.EndInit();

                return bitmapimage;
            }
        }
    }
    #endregion

    #region DataGridColumn
    public class ecDataGridColumn
    {
        public int ordnum;
        public string name;
        public string header;
        public string classname;
        public TextAlignment alignment;
        public string stringformat;
        public double width;
        public string stylename;
    }
    public class ecDataGridColumnDocID: ecDataGridColumn
    {
        public ecDataGridColumnDocID()
        {
            name = "DocID";
            classname = "Wpf256.CustomControls.ccLblTextBox";
            stringformat = "00000000;;########";
            alignment = TextAlignment.Right;   
            width = 60;
        }
    }
    public class ecDataGridColumnDocLet : ecDataGridColumn
    {
        public ecDataGridColumnDocLet()
        {
            classname = "Wpf256.CustomControls.ccLblTextBox";
            stringformat = "";
            alignment = TextAlignment.Center;
            width = 20;
        }
    }
    public class ecDataGridColumnDocPto : ecDataGridColumn
    {
        public ecDataGridColumnDocPto()
        {
            name = "DocPto";
            header = "PTO";
            classname = "Wpf256.CustomControls.ccLblTextBox";
            stringformat = "0000;;####";
            alignment = TextAlignment.Right;
            width = 40;
        }
    }
    public class ecDataGridColumnDocDate : ecDataGridColumn
    {
        public ecDataGridColumnDocDate()
        {
            ordnum = 1;
            name = "DocDate";
            header = "FECHA";
            classname = "Wpf256.CustomControls.ccLblDatePicker";
            stringformat = "dd/MM/yy";
            alignment = TextAlignment.Left;
            width = 80;
        }
    }
    public class ecDataGridColumnEntityID : ecDataGridColumn
    {
        public ecDataGridColumnEntityID()
        {
            classname = "Wpf256.CustomControls.ccLblTextBox";
            stringformat = "00000;;#####";
            alignment = TextAlignment.Center;
            width = 45;
        }
    }
    public class ecDataGridColumnEntityName : ecDataGridColumn
    {
        public ecDataGridColumnEntityName()
        {
            classname = "Wpf256.CustomControls.ccLblTextBox";
            stringformat = "";
            alignment = TextAlignment.Left;
            width = 200;
        }
    }
    public class ecDataGridColumnAmount : ecDataGridColumn
    {
        public ecDataGridColumnAmount()
        {
            name = "Amount";
            header = "IMPORTE";
            classname = "Wpf256.CustomControls.ccLblTextBox";
            stringformat = "###,###,###.00;;#";
            alignment = TextAlignment.Right;
            width = 90;
        }
    }
    #endregion

    #region WindowBehavior
    public class WindowBehavior
    {
        private static readonly Type OwnerType = typeof(WindowBehavior);

        #region HideCloseButton (attached property)

        public static readonly DependencyProperty HideCloseButtonProperty =
            DependencyProperty.RegisterAttached(
                "HideCloseButton",
                typeof(bool),
                OwnerType,
                new FrameworkPropertyMetadata(false, new PropertyChangedCallback(HideCloseButtonChangedCallback)));

        [AttachedPropertyBrowsableForType(typeof(Window))]
        public static bool GetHideCloseButton(Window obj)
        {
            return (bool)obj.GetValue(HideCloseButtonProperty);
        }

        [AttachedPropertyBrowsableForType(typeof(Window))]
        public static void SetHideCloseButton(Window obj, bool value)
        {
            obj.SetValue(HideCloseButtonProperty, value);
        }

        private static void HideCloseButtonChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var window = d as Window;
            if (window == null) return;

            var hideCloseButton = (bool)e.NewValue;
            if (hideCloseButton && !GetIsHiddenCloseButton(window))
            {
                if (!window.IsLoaded)
                {
                    window.Loaded += HideWhenLoadedDelegate;
                }
                else
                {
                    HideCloseButton(window);
                }
                SetIsHiddenCloseButton(window, true);
            }
            else if (!hideCloseButton && GetIsHiddenCloseButton(window))
            {
                if (!window.IsLoaded)
                {
                    window.Loaded -= ShowWhenLoadedDelegate;
                }
                else
                {
                    ShowCloseButton(window);
                }
                SetIsHiddenCloseButton(window, false);
            }
        }

        #region Win32 imports

        private const int GWL_STYLE = -16;
        private const int WS_SYSMENU = 0x80000;
        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        #endregion

        private static readonly RoutedEventHandler HideWhenLoadedDelegate = (sender, args) =>
        {
            if (sender is Window == false) return;
            var w = (Window)sender;
            HideCloseButton(w);
            w.Loaded -= HideWhenLoadedDelegate;
        };

        private static readonly RoutedEventHandler ShowWhenLoadedDelegate = (sender, args) =>
        {
            if (sender is Window == false) return;
            var w = (Window)sender;
            ShowCloseButton(w);
            w.Loaded -= ShowWhenLoadedDelegate;
        };

        private static void HideCloseButton(Window w)
        {
            var hwnd = new WindowInteropHelper(w).Handle;
            SetWindowLong(hwnd, GWL_STYLE, GetWindowLong(hwnd, GWL_STYLE) & ~WS_SYSMENU);
        }

        private static void ShowCloseButton(Window w)
        {
            var hwnd = new WindowInteropHelper(w).Handle;
            SetWindowLong(hwnd, GWL_STYLE, GetWindowLong(hwnd, GWL_STYLE) | WS_SYSMENU);
        }

        #endregion

        #region IsHiddenCloseButton (readonly attached property)

        private static readonly DependencyPropertyKey IsHiddenCloseButtonKey =
            DependencyProperty.RegisterAttachedReadOnly(
                "IsHiddenCloseButton",
                typeof(bool),
                OwnerType,
                new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty IsHiddenCloseButtonProperty =
            IsHiddenCloseButtonKey.DependencyProperty;

        [AttachedPropertyBrowsableForType(typeof(Window))]
        public static bool GetIsHiddenCloseButton(Window obj)
        {
            return (bool)obj.GetValue(IsHiddenCloseButtonProperty);
        }

        private static void SetIsHiddenCloseButton(Window obj, bool value)
        {
            obj.SetValue(IsHiddenCloseButtonKey, value);
        }

        #endregion

    }
    #endregion
}

