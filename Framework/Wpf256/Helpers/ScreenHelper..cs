using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Input;
using System.Data;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using System.Threading;
using System.Reflection;
using System.Windows.Controls;
using System;

namespace Wpf256
{
    public class ScreenHelper
    {
        #region SetWindowResolution
        public static void SetWindowResolution(bcMainWindow Win)
        {
            try
            {
                if (Win != null)
                {
                    try
                    {
                        foreach (cnChildForm chf in ControlsHelper.FindVisualChildren<cnChildForm>(Win))
                        {
                            chf.SetResolution();
                        }


                        if (bcApplication._UserLog != "" & !Win.SetScreenLogin)
                        {
                            Win.SetScreenLogin = true;
                            bcApplication.ScreenResolutionIndex = 0;
                            if (bcApplication._oUserLog.Resolution != "")
                            {
                                // si esta disponible aplica la resolucion seleccionada por el usuario
                                for (int i = 0; i < bcApplication.ScreenResolutions.Count; i++)
                                {
                                    if (bcApplication._oUserLog.Resolution == bcApplication.ScreenResolutions[i].Name)
                                    {
                                        bcApplication.ScreenResolutionIndex = i;
                                        break;
                                    }
                                }
                                // si no esta disponible aplica la resolucion mas aproximada
                                if (bcApplication.ScreenResolutionIndex == 0)
                                {
                                    double UserWinWidth = Convert.ToDouble(bcApplication._oUserLog.Resolution.Substring(0, bcApplication._oUserLog.Resolution.IndexOf("X") - 1));
                                    double UserWinHeight = Convert.ToDouble(bcApplication._oUserLog.Resolution.Substring(bcApplication._oUserLog.Resolution.IndexOf("X") + 1,
                                        bcApplication._oUserLog.Resolution.Length - bcApplication._oUserLog.Resolution.IndexOf("X") - 1));
                                    for (int i = 0; i < bcApplication.ScreenResolutions.Count; i++)
                                    {
                                        if (UserWinWidth >= bcApplication.ScreenResolutions[i].WinWidth & UserWinHeight >= bcApplication.ScreenResolutions[i].WinHeight)
                                        {
                                            bcApplication.ScreenResolutionIndex = i;
                                            break;
                                        }
                                    }
                                }

                            }
                            else bcApplication.ScreenResolutionIndex = 0;
                        }
                        SetCboScreenResolutions(Win);
                    }
                    catch { }
                    Win.Visibility = Visibility.Hidden;
                    double ScreenWidth = System.Windows.SystemParameters.PrimaryScreenWidth;
                    double ScreenHeight = System.Windows.SystemParameters.PrimaryScreenHeight;
                    foreach (var screen in System.Windows.Forms.Screen.AllScreens)
                    {
                        double screewidth = screen.Bounds.Size.Width;
                        double screenheight = screen.Bounds.Size.Height;
                        if (screewidth > ScreenWidth) ScreenWidth = screewidth;
                        if (screenheight > ScreenHeight) ScreenHeight = screenheight;
                    }

                    // cuando se abre la aplicacion por primera vez intenta hacerlo en el monitor identificado como principal
                    bool IsSetting = SetWinResolution(Win, ScreenHeight, ScreenWidth, !bcApplication._Login, bcApplication.ScreenNumber);
                    // sino puede buscara el monitor que tenga capacidad para la resolucion selecctionada
                    if (!IsSetting)
                    {
                        IsSetting = SetWinResolution(Win, ScreenHeight, ScreenWidth, false, 0);
                    }

                    double WinWidth = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinWidth -
                        bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinLeftMargin -
                        bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinRightMargin;
                    double WinHeight = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinHeight -
                        bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinTopMargin -
                        bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinBottomMargin;
                    if (Win.MaxHeight < WinHeight)
                        Win.MaxHeight = bcApplication.ScreenWorkAreaHeight + 20;
                    if (Win.MaxWidth < WinWidth)
                        Win.MaxWidth = bcApplication.ScreenWorkAreaWidth + 20;

                    Win.Width = WinWidth;
                    Win.Height = WinHeight;

                    if (Win.Height < bcApplication.PanelFlyHeight)
                    {
                        bcApplication.PanelFlyHeight = Win.Height - 30;
                    }
                    else
                    {
                        if (Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["MenuFlyHeight"]) < Win.Height)
                        {
                            bcApplication.PanelFlyHeight = Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["MenuFlyHeight"]);
                        }
                    }
                    //
                    var Men = (ucMenuTop)Win.FindName("ucMainMenu");
                    if (Men != null)
                    {
                        Men.Height = Win.Height - 40;
                        var Con = (Wpf256.MdiContainer)Men.FindName("cntMain");
                        if (Con != null)
                        {
                            Con.Height = Men.Height - 30;
                        }
                    }
                    Win.Visibility = Visibility.Visible;
                }
            }
            catch { }
        }

        private static bool SetWinResolution(bcMainWindow Win, double ScreenHeight, double ScreenWidth, bool IsPrimary, int ScreenNumber)
        {
            int Index = 0;
            #region Busca el Monitor Actual
            if (ScreenNumber > 0)
            {
                double ScreenPrimaryWidth = 0;
                foreach (var screen in System.Windows.Forms.Screen.AllScreens.Where(x => x.Primary))
                {
                    ScreenPrimaryWidth = screen.WorkingArea.Width;
                }
                foreach (var screen in System.Windows.Forms.Screen.AllScreens)
                {
                    Index++;
                    if (Win.Left > 0 & Win.Left < ScreenPrimaryWidth & screen.WorkingArea.Location.X == 0)
                    {
                        ScreenNumber = Index;
                        break;
                    }
                    else
                    {
                        if (Win.Left > 0 & Win.Left > ScreenPrimaryWidth & screen.WorkingArea.Location.X > ScreenPrimaryWidth)
                        {
                            ScreenNumber = Index;
                            break;
                        }
                        else
                        {
                            if (Win.Left < 0 & screen.WorkingArea.Location.X < 0)
                            {
                                ScreenNumber = Index;
                                break;
                            }
                        }
                    }
                }
            }
            #endregion
            bool RetVal = false;
            Index = 0;
            foreach (var screen in System.Windows.Forms.Screen.AllScreens)
            {
                Index++;
                double screenwidth = screen.Bounds.Size.Width;
                double screenheight = screen.Bounds.Size.Height;
                bool ok = IsPrimary ? (screen.Primary ? true : false) : true;
                ok = ScreenNumber > 0 & ScreenNumber != Index ? false : ok;
                if (bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinHeight > screenheight) ok = false;
                if (bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinWidth > screenwidth) ok = false;
                if (ok)
                {
                    bcApplication.ScreenWorkAreaHeight = screen.WorkingArea.Height;
                    bcApplication.ScreenWorkAreaWidth = screen.WorkingArea.Width;
                    bcApplication.ScreenNumber = Index;
                    System.Drawing.Rectangle r1 = screen.WorkingArea;
                    double WinTopFactor = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinHeight < ScreenHeight ?
                        (screenheight - bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinHeight) / 2 : 0;
                    double WinLeftFactor = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinWidth < ScreenWidth ?
                        (screenwidth - bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinWidth) / 2 : 0;
                    Win.Top = r1.Top + bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinTopMargin + WinTopFactor;
                    Win.Left = r1.Left + bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinLeftMargin + WinLeftFactor;
                    RetVal = true;
                }
            }
            return RetVal;
        }
        private static void SetCboScreenResolutions(bcMainWindow Win)
        {
            foreach (CustomControls.ccCboScreenResolutions cbo in ControlsHelper.FindVisualChildren<CustomControls.ccCboScreenResolutions>(Win))
            {
                CustomControls.bcComboBox val = cbo.Template.FindName("cbo", cbo) as CustomControls.bcComboBox;
                if (val != null)
                {
                    if (val.Items.Count == 0)
                    {
                        cbo.UpdList();
                        val.UpdList();
                    }
                    if (val.SelectedIndex != bcApplication.ScreenResolutionIndex)
                    {
                        val.SelectedIndex = bcApplication.ScreenResolutionIndex;
                    }
                }
                break;
            }
        }
        #endregion

        #region SetScreenResolutions
        public static void SetScreenResolutions()
        {
            double ScreenWidth = System.Windows.SystemParameters.PrimaryScreenWidth;
            double ScreenHeight = System.Windows.SystemParameters.PrimaryScreenHeight;
            foreach (var screen in System.Windows.Forms.Screen.AllScreens)
            {
                double screenwidth = screen.Bounds.Size.Width;
                double screenheight = screen.Bounds.Size.Height;
                if (screenwidth > ScreenWidth) ScreenWidth = screenwidth;
                if (screenheight > ScreenHeight) ScreenHeight = screenheight;
            }
            AddScreenResolutions(ScreenWidth, ScreenHeight, 2560, 1080);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1920, 1080);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1768, 992);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1680, 1200);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1600, 1024);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1600, 900);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1440, 900);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1400, 1050);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1400, 900);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1366, 768);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1360, 768);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1280, 1024);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1280, 900);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1280, 800);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1280, 768);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1280, 720);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1176, 664);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1152, 864);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1152, 648);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 1024, 768);
            AddScreenResolutions(ScreenWidth, ScreenHeight, 800, 600);
            bcApplication.ScreenResolutionIndex = bcApplication.ScreenResolutions.Count - 1;
        }
        private static void AddScreenResolutions(double ScreenWidth, double ScreenHeight,
            double WindowWidth, double WindowHeight)
        {
            string WindowResolution = WindowWidth.ToString().Trim() + " X " + WindowHeight.ToString().Trim();
            bcApplication.AllResolutions.Add(new Edl256.edScreenResolution
            {
                Name = WindowResolution,
                WinHeight = WindowHeight,
                WinWidth = WindowWidth,
            });
            if (ScreenWidth < WindowWidth || ScreenHeight < WindowHeight)
                return;
            bcApplication.ScreenResolutions.Add(new Edl256.edScreenResolution
            {
                Name = WindowResolution,
                WinHeight = WindowHeight,
                WinWidth = WindowWidth,
            });
        }
        #endregion
    }
}
