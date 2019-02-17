using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Wpf256
{
    #region InputBindingsBehavior
    /// <summary>
    /// Si lo aplico en un usercontrol (ej: ucCrud), significa que si por ejemplo aqui donde cargo las keybindings que manejan la toolbar (HelpToolBarCommand.SetKeyBindings(this))
    /// estas tendran prioridad de ejecucion sobre las keybinding de los controles (texbox, combos, etc) en el caso que tengan la misma keygesture
    /// si en la toolbar ctrl+g ejecuta en la toolbar el comando save, no ejecutara una combinacion definidad para los controles donde ctrl+g ejecute un comando que escriba "gat" sobre un textbox
    /// </summary>
    public class InputBindingsBehavior
    {
        public static readonly DependencyProperty TakesInputBindingPrecedenceProperty =
            DependencyProperty.RegisterAttached("TakesInputBindingPrecedence", typeof(bool), typeof(InputBindingsBehavior), new UIPropertyMetadata(false, OnTakesInputBindingPrecedenceChanged));

        public static bool GetTakesInputBindingPrecedence(UIElement obj)
        {
            return (bool)obj.GetValue(TakesInputBindingPrecedenceProperty);
        }

        public static void SetTakesInputBindingPrecedence(UIElement obj, bool value)
        {
            obj.SetValue(TakesInputBindingPrecedenceProperty, value);
        }

        private static void OnTakesInputBindingPrecedenceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((UIElement)d).PreviewKeyDown += new KeyEventHandler(InputBindingsBehavior_PreviewKeyDown);
        }

        private static void InputBindingsBehavior_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var uielement = (UIElement)sender;

            var foundBinding = uielement.InputBindings
                .OfType<KeyBinding>()
                .FirstOrDefault(kb => kb.Key == e.Key && kb.Modifiers == e.KeyboardDevice.Modifiers);

            if (foundBinding != null)
            {
                e.Handled = true;
                if (foundBinding.Command.CanExecute(foundBinding.CommandParameter))
                {
                    foundBinding.Command.Execute(foundBinding.CommandParameter);
                }
            }
        }
    }
    #endregion

    public class KeyBindingsHelper
    {
        #region SetKeyBinding
        public static void AddKeyBinding(FrameworkElement fe, ICommand ic)
        {
            for (int i = 0; i < bcApplication._oKeyBindings.Count; i++)
            {
                fe.InputBindings.Add(SetKeyBinding(fe, ic, bcApplication._oKeyBindings[i].KeyGesture, bcApplication._oKeyBindings[i].WriteText));
            }
        }
        private static KeyBinding SetKeyBinding(FrameworkElement fe, ICommand ic, string Gesture, string Texto)
        {
            object[] param = new object[2];
            param[0] = fe;
            param[1] = Texto;
            KeyBinding Kb = new KeyBinding()
            {
                Command = ic,
                CommandParameter = param
            };

            Gesture = Gesture.ToLower();
            if (Gesture.Contains("alt"))
                Kb.Modifiers = ModifierKeys.Alt;
            if (Gesture.Contains("shift"))
                Kb.Modifiers |= ModifierKeys.Shift;
            if (Gesture.Contains("ctrl") || Gesture.Contains("ctl"))
                Kb.Modifiers |= ModifierKeys.Control;
            string key =
                Gesture.Replace("+", "")
                    .Replace("-", "")
                    .Replace("_", "")
                    .Replace(" ", "")
                    .Replace("alt", "")
                    .Replace("shift", "")
                    .Replace("ctrl", "")
                    .Replace("ctl", "");
            key = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(key);
            if (!string.IsNullOrEmpty(key))
            {
                KeyConverter k = new KeyConverter();
                Kb.Key = (Key)k.ConvertFromString(key);
            }
            return Kb;
        }
        #endregion
    }
}
