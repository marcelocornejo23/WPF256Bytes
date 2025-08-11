using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Collections.Generic;

namespace Wpf256
{
    public class MdiForm : MdiChild
    {
        public string IconName;

        public MdiForm()
        {
            LayoutUpdated += OnLayoutUpdated;
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            #region Ajustar Margenes
            // si el formulario es muy ancho o muy alto por lo cual no entra en toda la pantalla
            // se ajustan los margenes para ubicarlo mas a la izquierda o mas arriba para intentar
            // que quede completamente si es posible dentro de toda la pantalla
            double AdjustWin = 30;
            var Con = (Wpf256.MdiContainer)this.FindName("cntMain");
            if (Con != null)
            {
                double ScreenWidth = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinWidth;
                double ScreenHeight = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinHeight;
                for (int i = 0; i < Con.Children.Count; i++)
                {
                    Wpf256.MdiChild mdiChild = Con.Children[i];
                    if (mdiChild is MdiForm)
                    {
                        if (mdiChild.FormID == this.FormID)
                        {
                            bool AdjustMargin = false;
                            double LeftMargin = mdiChild.Position.X;
                            double TopMargin = mdiChild.Position.Y;
                            double mdiWidth = mdiChild.Position.X + mdiChild.ActualWidth + AdjustWin;
                            double mdiHeight = mdiChild.Position.Y + mdiChild.ActualHeight + AdjustWin; ;
                            if (mdiWidth > ScreenWidth)
                            {
                                AdjustMargin = true;
                                LeftMargin = mdiWidth - ScreenWidth > mdiChild.Position.X ? 0 : mdiChild.Position.X - (mdiWidth - ScreenWidth);
                            }
                            if (mdiHeight > ScreenHeight)
                            {
                                AdjustMargin = true;
                                TopMargin = mdiHeight - ScreenHeight > mdiChild.Position.Y ? 0 : mdiChild.Position.Y - (mdiHeight - ScreenHeight);
                            }
                            if (AdjustMargin)
                            {
                                mdiChild.Position = new Point(LeftMargin, TopMargin);
                            }
                            break;
                        }
                    }
                }
            }
            #endregion

            CustomControls.bcMenuBtn vie = (CustomControls.bcMenuBtn)Template.FindName("IconMnu", this);
            if (vie != null)
            {
                string str = Properties.Resources.ResourceManager.GetObject(IconName) as string;
                vie.IconStyle = System.Windows.Media.Geometry.Parse(str);
            }
        }
        #endregion

        #region OnLayaoutUpdated
        private void OnLayoutUpdated(object sender, EventArgs e)
        {
            if (MdiFormVisible)
            {
                bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
                if (Win != null)
                {
                    var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                    if (Men != null)
                    {
                        var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                        if (Con != null)
                        {
                            double AdjutLeftMargin = 23;
                            double AdjustTopMargin = 130;
                            double LeftSecond = 0;
                            double LeftMargin = this.Position.X;
                            double TopMargin = this.Position.Y;
                            bool MdiOther = false;

                            #region MdiQuery MdiReport MdiWeb
                            for (int i = 0; i < Con.Children.Count; i++)
                            {
                                Wpf256.MdiChild mdiChild = Con.Children[i];
                                if (mdiChild is MdiQuery || mdiChild is MdiReport || mdiChild is MdiWeb)
                                {
                                    if (mdiChild.ParentFormID == this.FormID)
                                    {
                                        MdiOther = true;
                                        double LeftFactor = this.ActualWidth;
                                        if (mdiChild is MdiReport)
                                        {
                                            LeftFactor = mdiChild.ActualWidth + this.ActualWidth < Win.ActualWidth ? this.ActualWidth :
                                                Win.ActualWidth - mdiChild.ActualWidth - LeftSecond;
                                        }
                                        if (mdiChild is MdiWeb)
                                        {
                                            LeftFactor = mdiChild.ActualWidth + this.ActualWidth < Win.ActualWidth ? this.ActualWidth :
                                                Win.ActualWidth - mdiChild.ActualWidth - LeftSecond;
                                        }
                                        if (mdiChild is MdiQuery)
                                        {
                                            double ScreenWidth = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinWidth;
                                            if (LeftFactor + mdiChild.ActualWidth + LeftMargin > ScreenWidth - 20)
                                            {
                                                LeftFactor = ScreenWidth - mdiChild.ActualWidth - AdjutLeftMargin - LeftMargin;
                                            }
                                        }
                                        if (LeftMargin + mdiChild.Width > Win.Width)
                                        {
                                            LeftMargin = Win.Width - mdiChild.Width - 10;
                                        }
                                        mdiChild.Margin = new Thickness(LeftMargin + LeftFactor, TopMargin, 0, 0);
                                        LeftMargin += 20;
                                        TopMargin += 20;
                                        LeftSecond = 20;
                                    }
                                }
                            }
                            #endregion

                            #region MdiFiles
                            LeftMargin = this.Position.X;
                            TopMargin = this.Position.Y;
                            for (int i = 0; i < Con.Children.Count; i++)
                            {
                                Wpf256.MdiChild mdiChild = Con.Children[i];
                                if (mdiChild is MdiFiles)
                                {
                                    if (mdiChild.ParentFormID == this.FormID)
                                    {
                                        if (MdiOther)
                                        {
                                            double TopFactor = this.ActualHeight;
                                            double ScreenHeight = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinHeight;
                                            if (TopFactor + mdiChild.ActualHeight + TopMargin > ScreenHeight)
                                            {
                                                TopFactor = ScreenHeight - mdiChild.ActualHeight - AdjustTopMargin;
                                                TopMargin = 0;
                                            }
                                            if (LeftMargin + mdiChild.ActualWidth > Win.Width)
                                            {
                                                LeftMargin = Win.Width - mdiChild.Width - 10;
                                            }
                                            mdiChild.Margin = new Thickness(LeftMargin, TopMargin + TopFactor, 0, 0);
                                        }
                                        else
                                        {
                                            double LeftFactor = this.ActualWidth;
                                            double ScreenWidth = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinWidth;
                                            if (LeftFactor + mdiChild.ActualWidth + LeftMargin > ScreenWidth)
                                            {
                                                LeftFactor = ScreenWidth - mdiChild.ActualWidth - AdjutLeftMargin - LeftMargin;
                                            }
                                            if (LeftMargin + mdiChild.ActualWidth > Win.Width)
                                            {
                                                LeftMargin = Win.Width - mdiChild.Width - 10;
                                            }
                                            mdiChild.Margin = new Thickness(LeftMargin + LeftFactor, TopMargin, 0, 0);
                                            LeftMargin += 20;
                                            TopMargin += 20;
                                            LeftSecond = 20;
                                        }
                                    }
                                }
                            }
                            #endregion
                        }
                    }
                }
            }
        }
        #endregion

        #region QueryClose
        public override void QueryClose()
        {
            if (MdiFormVisible)
            {
                bcMainWindow Win = Window.GetWindow(this) as bcMainWindow;
                if (Win != null)
                {
                    var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                    if (Men != null)
                    {
                        var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                        if (Con != null)
                        {
                            for (int i = 0; i < Con.Children.Count; i++)
                            {
                                Wpf256.MdiChild mdiChild = Con.Children[i];
                                if (mdiChild is MdiQuery || mdiChild is MdiReport || mdiChild is MdiFiles || mdiChild is MdiWeb)
                                {
                                    if (mdiChild.ParentFormID == this.FormID)
                                    {
                                        mdiChild.Close();
                                        i -= 1;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        #endregion
    }
}