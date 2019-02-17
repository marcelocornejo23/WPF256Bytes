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
    public class bcScrollViewer: ScrollViewer
    {
        //private Boolean AutoScroll = true;
        /// <summary>
        /// CONTINUAR PROGRAMACION
        /// CON ESTE EVENTO DETECTO CUANDO SE PRESIONA EN EL MENU PRODUCCION Y SE MUEVE LA BARRA VERTICAL DEL SCROLLVIEWER
        /// CODIFICAR PARA QUE MUEVA EL SCROLL MOSTRANDO LOS ITEMS DEL MENU PRODUCCION
        /// </summary>
        public bcScrollViewer()
        {
            ScrollChanged += OnScrollChanged;
        }


        #region OnScrollChanged
        private void OnScrollChanged(Object sender, ScrollChangedEventArgs e)
        {
            //var status = "ExtentHeight is now " + e.ExtentHeight.ToString();
            //status += "\nExtentWidth is now " + e.ExtentWidth.ToString();
            //status += "\nExtentHeightChange was " + e.ExtentHeightChange.ToString();
            //status += "\nExtentWidthChange was " + e.ExtentWidthChange.ToString();
            //status += "\nHorizontalOffset is now " + e.HorizontalOffset.ToString();
            //status += "\nVerticalOffset is now " + e.VerticalOffset.ToString();
            //status += "\nHorizontalChange was " + e.HorizontalChange.ToString();
            //status += "\nVerticalChange was " + e.VerticalChange.ToString();
            //MessageBox.Show(status);

            // User scroll event : set or unset autoscroll mode
            //if (e.ExtentHeightChange == 0)
            //{   // Content unchanged : user scroll event
            //    if (VerticalOffset == ScrollableHeight)
            //    {   // Scroll bar is in bottom
            //        // Set autoscroll mode
            //        AutoScroll = true;
            //    }
            //    else
            //    {   // Scroll bar isn't in bottom
            //        // Unset autoscroll mode
            //        AutoScroll = false;
            //    }
            //}

            //// Content scroll event : autoscroll eventually
            //if (AutoScroll && e.ExtentHeightChange != 0)
            //{   // Content changed and autoscroll mode set
            //    // Autoscroll
            //    ScrollToVerticalOffset(ExtentHeight);
            //}
        }
        #endregion
    }
}
