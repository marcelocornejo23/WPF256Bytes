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
    public class bcTextBlock : TextBlock
    {
        public double OriginalWidth = 0;
        public double OriginalFont = 0;
        public bcTextBlock()
        {
            SizeChanged += OnSizeChanged;
        }

        #region SizeChanged
        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            try
            {
                TextBlock tmp = sender as TextBlock;
                if (OriginalWidth == 0 & e.PreviousSize.Width != 0)
                {
                    OriginalWidth = e.PreviousSize.Width;
                    OriginalFont = tmp.FontSize;
                }
                if (OriginalWidth != 0)
                {
                    double xchange = e.NewSize.Width / OriginalWidth;
                    tmp.FontSize = OriginalFont * xchange;
                }
            }
            catch (Exception exCmd)
            {
                CustomControls.TaskDialog.ShowException("RESIZE ERROR BCTEXTBLOCK", exCmd);
            }
        }
        #endregion
    }

    public class bcTextBlox : TextBox
    {
        public double OriginalWidth = 0;
        public double OriginalFont = 0;

        public bcTextBlox()
        {
            SizeChanged += OnSizeChanged;
        }

        #region SizeChanged
        private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            try
            {
                Control tmp = sender as Control;
                if (OriginalWidth == 0 & e.PreviousSize.Width != 0)
                {
                    OriginalWidth = e.PreviousSize.Width;
                    OriginalFont = tmp.FontSize;
                }
                if (OriginalWidth != 0)
                {
                    double xchange = e.NewSize.Width / OriginalWidth;
                    tmp.FontSize = OriginalFont * xchange;
                }
            }
            catch (Exception oEx)
            {
                CustomControls.TaskDialog.ShowException("RESIZE ERROR BCTEXTBLOX", oEx);
            }
        }
        #endregion
    }
}
