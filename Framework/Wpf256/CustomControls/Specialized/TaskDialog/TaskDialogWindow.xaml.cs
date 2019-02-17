using System;
using System.Media;
using System.Windows.Input;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using System.Windows.Controls;

namespace Wpf256.CustomControls
{
    /// Interaction logic for TaskDialogWindow.xaml
    public partial class TaskDialogWindow : InteropWindow
    {
        internal TaskDialogWindow()
        {
            InitializeComponent();
        }

        #region hide close button
        private const int GWL_STYLE = -16;
        private const int WS_SYSMENU = 0x80000;
        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        #endregion

        protected override void OnShowWindow()
        {
            #region hide close button
            var hwnd = new WindowInteropHelper(this).Handle;
            SetWindowLong(hwnd, GWL_STYLE, GetWindowLong(hwnd, GWL_STYLE) & ~WS_SYSMENU);
            #endregion

            // Plays a system sound when the window is initialized (shown)
            TaskDialog td = Content as TaskDialog;
            if (td != null)
            {
                td.OnWindowInitialized();       // raises the WindowInitialized event
                switch (td.SystemSound)
                {
                    case TaskDialogSound.Beep:
                        SystemSounds.Beep.Play();
                        break;

                    case TaskDialogSound.Exclamation:
                        SystemSounds.Exclamation.Play();
                        break;

                    case TaskDialogSound.Hand:
                        SystemSounds.Hand.Play();
                        break;

                    case TaskDialogSound.Question:
                        SystemSounds.Question.Play();
                        break;

                    case TaskDialogSound.Asterisk:
                        SystemSounds.Asterisk.Play();
                        break;
                }
            }
        }
        protected override void OnClosed(EventArgs e)
        {
            TaskDialog td = Content as TaskDialog;
            if (td != null)
                td.OnClosing();

            this.Content = null;
            base.OnClosed(e);
        }

        protected override void OnKeyUp(System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                TaskDialog td = Content as TaskDialog;
                if (td != null)
                    td.OnEscape();
            }
        }
    }
}
