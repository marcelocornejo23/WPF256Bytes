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
                    Win.Width = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinWidth -
                        bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinLeftMargin -
                        bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinRightMargin;
                    Win.Height = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinHeight -
                        bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinTopMargin -
                        bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinBottomMargin;
                    if(Win.Height<bcApplication.PanelFlyHeight)
                    {
                        bcApplication.PanelFlyHeight = Win.Height - 30;
                    }
                    else
                    {
                        if(Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["MenuFlyHeight"]) <Win.Height)
                        {
                            bcApplication.PanelFlyHeight = Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["MenuFlyHeight"]);
                        }
                    }
                    // abre la aplicacion en el monitor identificado como principal
                    foreach (var screen in System.Windows.Forms.Screen.AllScreens)
                    {
                        if (screen.Primary)
                        {
                            System.Drawing.Rectangle r1 = screen.WorkingArea;
                            double WinTopFactor = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinHeight < ScreenHeight ?
                                (ScreenHeight - bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinHeight) / 2 : 0;
                            double WinLeftFactor = bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinWidth < ScreenWidth ?
                                (ScreenWidth - bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinWidth) / 2 : 0;
                            Win.Top = r1.Top + bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinTopMargin + WinTopFactor;
                            Win.Left = r1.Left + bcApplication.ScreenResolutions[bcApplication.ScreenResolutionIndex].WinLeftMargin + WinLeftFactor;
                        }
                    }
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
                    val.SelectedIndex = bcApplication.ScreenResolutionIndex;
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
                if (screen.Primary)
                {
                    string scrsize = screen.WorkingArea.Size.ToString();
                    //string swidth = scrsize.Substring(scrsize.LastIndexOf("=") + 1, scrsize.Length - 2 - scrsize.LastIndexOf("="));
                    double scrwidth = Convert.ToDouble(scrsize.Substring(7, scrsize.IndexOf(",") - 7));
                    double scrheight = Convert.ToDouble(scrsize.Substring(scrsize.LastIndexOf("=") + 1, scrsize.Length - 2 - scrsize.LastIndexOf("=")));
                    //if (ScreenWidth > scrwidth)
                    //    ScreenWidth = scrwidth;
                    //if (ScreenHeight > scrheight)
                    //    ScreenHeight = scrheight;
                }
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
            //if (ScreenWidth < WindowWidth || ScreenHeight < WindowHeight)
            //    return;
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
