using System;
using System.Reflection;
using System.Security;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Wpf256.CustomControls
{
    [TemplatePart(Name = "Part_Button1", Type = typeof(Button))]
    [TemplatePart(Name = "Part_Button2", Type = typeof(Button))]
    [TemplatePart(Name = "Part_Button3", Type = typeof(Button))]
    public sealed class TaskDialog : HeaderedContentControl
    {
        public event TaskDialogEventHandler WindowInitialized;
        private InteropWindowZOrder _topMost;
        private TaskDialogResult _defaultResult;

        private int MenuID;
        private int AlertUserLevelID;
        private bool AlertSaveMessage;

        #region Construction

        static TaskDialog()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TaskDialog), new FrameworkPropertyMetadata(typeof(TaskDialog)));
        }

        public TaskDialog()
        {
            ToggleButtonTexts = new TaskDialogToggleButtonTexts();

            // create the default TemplateSelector's
            HeaderTemplateSelector = new HeaderDataTemplateSelector();
            ContentTemplateSelector = new ContentDataTemplateSelector();
            DetailTemplateSelector = new DetailDataTemplateSelector();
            FooterTemplateSelector = new FooterDataTemplateSelector();
            // create a host window and set it's content to the Task dialog.
            TaskDialogWindow = new TaskDialogWindow { Content = this, IsModal = true };
        }

        #endregion

        #region Overrides
        /// <summary>
        ///     OnApplyTemplate override
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            SetUpButtonCommandBindings();
        }
        #endregion

        #region Show Methods

        #region Static Generic Show Methods
        [SecurityCritical]
        public static void Show(string content)
        {
            Show(null, content, null, null, TaskDialogIcon.None, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static void Show(string header, string content)
        {
            Show(header, content, null, null, TaskDialogIcon.None, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static void Show(string content, TaskDialogIcon icon)
        {
            Show(null, content, null, null, icon, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static void Show(string header, string content, TaskDialogIcon icon)
        {
            Show(header, content, null, null, icon, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static void Show(string header, string content, string footer, TaskDialogIcon headerIcon, TaskDialogIcon footerIcon)
        {
            Show(header, content, null, footer, headerIcon, footerIcon);
        }

        [SecurityCritical]
        public static void Show(string header, string content, string detail, string footer,
            TaskDialogIcon headerIcon, TaskDialogIcon footerIcon)
        {
            if (headerIcon == TaskDialogIcon.None)
                headerIcon = TaskDialogIcon.Information;
            TaskDialog td = new TaskDialog
            {
                TaskDialogButton = TaskDialogButton.Ok,
                DefaultResult = TaskDialogResult.None,
                HeaderIcon = headerIcon,
                Header = header == null ? "ALERTA DEL SISTEMA" : header,
                Content = content,
                Detail = detail,
                Footer = footer,
                FooterIcon = footerIcon,
            };
            td.TaskDialogWindow.Title = System.Configuration.ConfigurationManager.AppSettings["appname"];
            td.DialogType = TaskDialogType.Dialog;
            switch (td.HeaderIcon)
            {
                case TaskDialogIcon.None:
                case TaskDialogIcon.Shield:
                case TaskDialogIcon.Information:
                    td.SystemSound = TaskDialogSound.Beep;
                    break;
                case TaskDialogIcon.Question:
                    td.SystemSound = TaskDialogSound.Question;
                    break;
                case TaskDialogIcon.Error:
                    td.SystemSound = TaskDialogSound.Hand;
                    break;

                case TaskDialogIcon.Warning:
                    td.SystemSound = TaskDialogSound.Exclamation;
                    break;
            }
            TaskDialogWindow window = td.TaskDialogWindow;
            window.IsCloseButtonEnabled = false;
            window.ParentWindow = Application.Current.MainWindow;
            window.ShowDialog();
        }
        #endregion

        #region Static Generic ShowCancelOk Methods
        [SecurityCritical]
        public static MessageBoxResult ShowCancelOk(string ok, string content)
        {
            return ShowOkCancel(ok, null, content, null, null, TaskDialogResult.Button2, TaskDialogIcon.None, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowCancelOk(string ok, string header, string content)
        {
            return ShowOkCancel(ok, header, content, null, null, TaskDialogResult.Button2, TaskDialogIcon.None, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowCancelOk(string ok, string content, TaskDialogIcon icon)
        {
            return ShowOkCancel(ok, null, content, null, null, TaskDialogResult.Button2, icon, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowCancelOk(string ok, string header, string content, TaskDialogIcon icon)
        {
            return ShowOkCancel(ok, header, content, null, null, TaskDialogResult.Button2, icon, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowCancelOk(string ok, string header, string content, string footer, TaskDialogIcon headerIcon, TaskDialogIcon footerIcon)
        {
            return ShowOkCancel(ok, header, content, null, footer, TaskDialogResult.Button2, headerIcon, footerIcon);
        }
        #endregion

        #region Static Generic ShowOkCancel Methods
        [SecurityCritical]
        public static MessageBoxResult ShowOkCancel(string ok, string content)
        {
            return ShowOkCancel(ok, null, content, null, null, TaskDialogResult.Button1, TaskDialogIcon.None, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowOkCancel(string ok, string header, string content)
        {
            return ShowOkCancel(ok, header, content, null, null, TaskDialogResult.Button1, TaskDialogIcon.None, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowOkCancel(string ok, string content, TaskDialogIcon icon)
        {
            return ShowOkCancel(ok, null, content, null, null, TaskDialogResult.Button1, icon, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowOkCancel(string ok, string header, string content, TaskDialogIcon icon)
        {
            return ShowOkCancel(ok, header, content, null, null, TaskDialogResult.Button1, icon, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowOkCancel(string ok, string header, string content, string footer, TaskDialogIcon headerIcon, TaskDialogIcon footerIcon)
        {
            return ShowOkCancel(ok, header, content, null, footer, TaskDialogResult.Button1, headerIcon, footerIcon);
        }

        [SecurityCritical]
        public static MessageBoxResult ShowOkCancel(string ok, string header, string content, string detail, string footer,
            TaskDialogResult defaultResult, TaskDialogIcon headerIcon, TaskDialogIcon footerIcon)
        {
            if (headerIcon == TaskDialogIcon.None)
                headerIcon = TaskDialogIcon.Information;
            TaskDialog td = new TaskDialog
            {
                TaskDialogButton = TaskDialogButton.Custom,
                Button1Text = ok,
                Button2Text = "Cancelar",
                DefaultResult = defaultResult,
                HeaderIcon = headerIcon,
                Header = header == null ? "ALERTA DEL SISTEMA" : header,
                Content = content,
                Detail = detail,
                Footer = footer,
                FooterIcon = footerIcon,
            };
            td.TaskDialogWindow.Title = System.Configuration.ConfigurationManager.AppSettings["appname"];
            td.DialogType = TaskDialogType.Dialog;
            switch (td.HeaderIcon)
            {
                case TaskDialogIcon.None:
                case TaskDialogIcon.Shield:
                case TaskDialogIcon.Information:
                    td.SystemSound = TaskDialogSound.Beep;
                    break;
                case TaskDialogIcon.Question:
                    td.SystemSound = TaskDialogSound.Question;
                    break;
                case TaskDialogIcon.Error:
                    td.SystemSound = TaskDialogSound.Hand;
                    break;

                case TaskDialogIcon.Warning:
                    td.SystemSound = TaskDialogSound.Exclamation;
                    break;
            }
            TaskDialogWindow window = td.TaskDialogWindow;
            window.ParentWindow = Application.Current.MainWindow;
            window.ShowDialog();
            if (td.Result == TaskDialogResult.Button1)
                return MessageBoxResult.OK;
            else
                return MessageBoxResult.No;
        }
        #endregion

        #region Static Generic ShowNoYes Methods
        [SecurityCritical]
        public static MessageBoxResult ShowNoYes(string content)
        {
            return ShowYesNo(null, content, null, null, TaskDialogResult.Button2, TaskDialogIcon.Question, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowNoYes(string header, string content)
        {
            return ShowYesNo(header, content, null, null, TaskDialogResult.Button2, TaskDialogIcon.Question, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowNoYes(string content, TaskDialogIcon icon)
        {
            return ShowYesNo(null, content, null, null, TaskDialogResult.Button2, icon, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowNoYes(string header, string content, TaskDialogIcon icon)
        {
            return ShowYesNo(header, content, null, null, TaskDialogResult.Button2, icon, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowNoYes(string header, string content, string footer, TaskDialogIcon headerIcon, TaskDialogIcon footerIcon)
        {
            return ShowYesNo(header, content, null, footer, TaskDialogResult.Button2, headerIcon, footerIcon);
        }
        #endregion

        #region Static Generic ShowYesNo Methods
        [SecurityCritical]
        public static MessageBoxResult ShowYesNo(string content)
        {
            return ShowYesNo(null, content, null, null, TaskDialogResult.Button1, TaskDialogIcon.Question, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowYesNo(string header, string content)
        {
            return ShowYesNo(header, content, null, null, TaskDialogResult.Button1, TaskDialogIcon.Question, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowYesNo(string content, TaskDialogIcon icon)
        {
            return ShowYesNo(null, content, null, null, TaskDialogResult.Button1, icon, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowYesNo(string header, string content, TaskDialogIcon icon)
        {
            return ShowYesNo(header, content, null, null, TaskDialogResult.Button1, icon, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowYesNo(string header, string content, string footer, TaskDialogIcon headerIcon, TaskDialogIcon footerIcon)
        {
            return ShowYesNo(header, content, null, footer, TaskDialogResult.Button1, headerIcon, footerIcon);
        }

        [SecurityCritical]
        public static MessageBoxResult ShowYesNo(string header, string content, string detail, string footer,
            TaskDialogResult defaultResult, TaskDialogIcon headerIcon, TaskDialogIcon footerIcon)
        {
            if (headerIcon == TaskDialogIcon.None)
                headerIcon = TaskDialogIcon.Information;
            TaskDialog td = new TaskDialog
            {
                TaskDialogButton = TaskDialogButton.Custom,
                Button1Text = "Si",
                Button2Text = "No",
                DefaultResult = defaultResult,
                HeaderIcon = headerIcon,
                Header = header == null ? "ALERTA DEL SISTEMA" : header,
                Content = content,
                Detail = detail,
                Footer = footer,
                FooterIcon = footerIcon,
            };
            td.TaskDialogWindow.Title = System.Configuration.ConfigurationManager.AppSettings["appname"];
            td.DialogType = TaskDialogType.Dialog;
            switch (td.HeaderIcon)
            {
                case TaskDialogIcon.None:
                case TaskDialogIcon.Shield:
                case TaskDialogIcon.Information:
                    td.SystemSound = TaskDialogSound.Beep;
                    break;
                case TaskDialogIcon.Question:
                    td.SystemSound = TaskDialogSound.Question;
                    break;
                case TaskDialogIcon.Error:
                    td.SystemSound = TaskDialogSound.Hand;
                    break;

                case TaskDialogIcon.Warning:
                    td.SystemSound = TaskDialogSound.Exclamation;
                    break;
            }
            TaskDialogWindow window = td.TaskDialogWindow;
            window.IsCloseButtonEnabled = false;
            window.ParentWindow = Application.Current.MainWindow;
            window.ShowDialog();
            if (td.Result == TaskDialogResult.Button1)
                return MessageBoxResult.Yes;
            else
                return MessageBoxResult.No;
        }
        #endregion

        #region Static Generic ShowYesNoCancel Methods
        [SecurityCritical]
        public static MessageBoxResult ShowYesNoCancel(string content, MessageBoxResult defaultResult)
        {
            return ShowYesNoCancel(null, content, null, null, defaultResult, TaskDialogIcon.Question, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowYesNoCancel(string header, string content, MessageBoxResult defaultResult)
        {
            return ShowYesNoCancel(header, content, null, null, defaultResult, TaskDialogIcon.Question, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowYesNoCancel(string content, MessageBoxResult defaultResult, TaskDialogIcon icon)
        {
            return ShowYesNoCancel(null, content, null, null, defaultResult, icon, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowYesNoCancel(string header, string content, MessageBoxResult defaultResult, TaskDialogIcon icon)
        {
            return ShowYesNoCancel(header, content, null, null, defaultResult, icon, TaskDialogIcon.None);
        }
        [SecurityCritical]
        public static MessageBoxResult ShowYesNoCancel(string header, string content, string footer,
            MessageBoxResult defaultResult, TaskDialogIcon headerIcon, TaskDialogIcon footerIcon)
        {
            return ShowYesNoCancel(header, content, null, footer, defaultResult, headerIcon, footerIcon);
        }

        [SecurityCritical]
        public static MessageBoxResult ShowYesNoCancel(string header, string content, string detail, string footer,
           MessageBoxResult defaultResult, TaskDialogIcon headerIcon, TaskDialogIcon footerIcon)
        {
            if (headerIcon == TaskDialogIcon.None)
                headerIcon = TaskDialogIcon.Information;
            TaskDialogResult defaultButton = TaskDialogResult.None;
            switch (defaultResult)
            {
                case MessageBoxResult.Yes:
                    defaultButton = TaskDialogResult.Button1;
                    break;
                case MessageBoxResult.No:
                    defaultButton = TaskDialogResult.Button2;
                    break;
                case MessageBoxResult.Cancel:
                    defaultButton = TaskDialogResult.Button3;
                    break;
            }

            TaskDialog td = new TaskDialog
            {
                TaskDialogButton = TaskDialogButton.Custom,
                Button1Text = "Si",
                Button2Text = "No",
                Button3Text = "Cancelar",
                DefaultResult = defaultButton,
                HeaderIcon = headerIcon,
                Header = header == null ? "ALERTA DEL SISTEMA" : header,
                Content = content,
                Detail = detail,
                Footer = footer,
                FooterIcon = footerIcon,
            };
            td.TaskDialogWindow.Title = System.Configuration.ConfigurationManager.AppSettings["appname"];
            td.DialogType = TaskDialogType.Dialog;
            switch (td.HeaderIcon)
            {
                case TaskDialogIcon.None:
                case TaskDialogIcon.Shield:
                case TaskDialogIcon.Information:
                    td.SystemSound = TaskDialogSound.Beep;
                    break;
                case TaskDialogIcon.Question:
                    td.SystemSound = TaskDialogSound.Question;
                    break;
                case TaskDialogIcon.Error:
                    td.SystemSound = TaskDialogSound.Hand;
                    break;

                case TaskDialogIcon.Warning:
                    td.SystemSound = TaskDialogSound.Exclamation;
                    break;
            }
            TaskDialogWindow window = td.TaskDialogWindow;
            window.IsCloseButtonEnabled = false;
            window.ParentWindow = Application.Current.MainWindow;
            window.ShowDialog();
            MessageBoxResult ErrValue = MessageBoxResult.None;
            switch (td.Result)
            {
                case TaskDialogResult.Button1:
                    ErrValue = MessageBoxResult.Yes;
                    break;
                case TaskDialogResult.Button2:
                    ErrValue = MessageBoxResult.No;
                    break;
                case TaskDialogResult.Button3:
                    ErrValue = MessageBoxResult.Cancel;
                    break;
            }
            return ErrValue;
        }
        #endregion

        #region Static ShowWarning Method
        public static void ShowWarning(string content)
        {
            ShowWarning(null, content, null);
        }
        public static void ShowWarning(string header, string content)
        {
            ShowWarning(header, content, null);
        }
        public static void ShowWarning(Exception exception)
        {
            ShowWarning(exception.Message, exception.Source, exception.StackTrace);
        }

        public static void ShowWarning(string Header, Exception exception)
        {
            ShowWarning(Header, exception.Message, exception.StackTrace);
        }
        public static void ShowWarning(string header, string content, string detail)
        {
            try
            {
                TaskDialog td = new TaskDialog
                {
                    TaskDialogButton = TaskDialogButton.Ok,
                    DefaultResult = TaskDialogResult.None,
                    HeaderIcon = TaskDialogIcon.Warning,
                    Header = header == null ? "ALERTA DEL SISTEMA" : header,
                    Content = content,
                    Detail = detail,
                    SystemSound = TaskDialogSound.Exclamation,
                    ToggleButtonTexts = new TaskDialogToggleButtonTexts { ExpandText = "Ver Detalle de la Alerta", CollapseText = "Ocultar Detalle de la Alerta" }
                };
                TaskDialogWindow window = td.TaskDialogWindow;
                td.DialogType = TaskDialogType.Warning;
                window.IsCloseButtonEnabled = false;
                window.ParentWindow = Application.Current.MainWindow;
                window.Title = System.Configuration.ConfigurationManager.AppSettings["appname"];
                //string EntryAssembly = Assembly.GetEntryAssembly().GetName().Name;
                //string ExecutingAssembly = Assembly.GetExecutingAssembly().GetName().Name;
                //if (System.Configuration.ConfigurationManager.AppSettings["appicon"] == "")
                //    window.Icon = BaseHelper.GetImageSourceFromResource(ExecutingAssembly, "/Resources/Icon256Bytes.png");
                //else
                //    window.Icon = BaseHelper.GetImageSourceFromResource(EntryAssembly, "/Resources/" + System.Configuration.ConfigurationManager.AppSettings["appicon"]);
                window.ShowDialog();
            }
            catch { }
        }
        #endregion

        #region ShowWarningQuestion Method
        [SecurityCritical]
        public static MessageBoxResult ShowWarningYesNo(string header, string content)
        {
            return ShowWarningQuestion(header, content, TaskDialogResult.Button1);
        }

        [SecurityCritical]
        public static MessageBoxResult ShowWarningNoYes(string header, string content)
        {
            return ShowWarningQuestion(header, content, TaskDialogResult.Button2);
        }

        [SecurityCritical]
        public static MessageBoxResult ShowWarningQuestion(string header, string content, TaskDialogResult defaultResult)
        {
            TaskDialog td = new TaskDialog
            {
                TaskDialogButton = TaskDialogButton.Custom,
                Button1Text = "Si",
                Button2Text = "No",
                DefaultResult = defaultResult,
                HeaderIcon = TaskDialogIcon.Warning,
                Header = header,
                Content = content,
                Detail = "",
                SystemSound = TaskDialogSound.Exclamation,
                ToggleButtonTexts = new TaskDialogToggleButtonTexts { ExpandText = "Ver Detalle de la Alerta", CollapseText = "Ocultar Detalle de la Alerta" }
            };
            TaskDialogWindow window = td.TaskDialogWindow;
            td.DialogType = TaskDialogType.Warning;
            window.IsCloseButtonEnabled = false;
            window.ParentWindow = Application.Current.MainWindow;
            window.Title = System.Configuration.ConfigurationManager.AppSettings["appname"];
            window.ShowDialog();
            MessageBoxResult retValue = MessageBoxResult.None;
            switch (td.Result)
            {
                case TaskDialogResult.Button1:
                    retValue = MessageBoxResult.Yes;
                    break;
                case TaskDialogResult.Button2:
                    retValue = MessageBoxResult.No;
                    break;
            }
            return retValue;
        }
        #endregion

        #region Static ShowException Method
        public static void ShowException(Exception exception)
        {
            ShowException(string.Format("Ha Ocurrido un Error Inesperado", exception.GetType().Name), exception);
        }

        public static void ShowException(string header, Exception exception)
        {
            string numbermsg = "";
            string detailmsg = "";
            string[] RetVal = CustomMessage(exception.Message);
            string errormsg = RetVal[0];
            if (errormsg.Substring(0, 8) == "Error Nº")
            {
                errormsg = errormsg.Replace("Message ", "");
                detailmsg = errormsg;
                errormsg = errormsg.Substring(errormsg.LastIndexOf("Error Nº"), errormsg.Length - errormsg.LastIndexOf("Error Nº"));
                errormsg = errormsg.Substring(0, errormsg.IndexOf(", Number")).ToUpper(); ;
                numbermsg = BaseHelper.LSpace(errormsg.Substring(0, 17), 30);
                errormsg = errormsg.Substring(19, errormsg.Length - 19);
            }
            TaskDialog td = new TaskDialog
            {
                TaskDialogButton = TaskDialogButton.Ok,
                DefaultResult = TaskDialogResult.None,
                HeaderIcon = TaskDialogIcon.Error,
                Header = RetVal[1] != "" ? RetVal[1] : header,
                Content = errormsg,
                Detail = detailmsg.Length == 0 ? exception.StackTrace : detailmsg + Environment.NewLine + Environment.NewLine + exception.StackTrace,
                SystemSound = TaskDialogSound.Hand,
                ToggleButtonTexts = new TaskDialogToggleButtonTexts { ExpandText = "Ver Traza del Error" + numbermsg, CollapseText = "Ocultar Traza del Error" + numbermsg }
            };
            TaskDialogWindow window = td.TaskDialogWindow;
            td.DialogType = TaskDialogType.Exception;
            window.IsCloseButtonEnabled = false;
            window.ParentWindow = Application.Current.MainWindow;
            window.Title = System.Configuration.ConfigurationManager.AppSettings["appname"];
            window.ShowDialog();
        }
        #endregion

        #region Static ShowPassword Method
        public static bool ShowPassword(cnChildForm ucParent, string content)
        {
            return ShowPassword(ucParent, null, content, null, false);
        }
        public static bool ShowPassword(cnChildForm ucParent, string content, bool hascancel)
        {
            return ShowPassword(ucParent, null, content, null, hascancel);
        }
        public static bool ShowPassword(cnChildForm ucParent, string header, string content)
        {
            return ShowPassword(ucParent, header, content, null, false);
        }
        public static bool ShowPassword(cnChildForm ucParent, string header, string content, bool hascancel)
        {
            return ShowPassword(ucParent, header, content, null, hascancel);
        }
        public static bool ShowPassword(cnChildForm ucParent, Exception exception)
        {
            return ShowPassword(ucParent, exception.Message, exception.Source, exception.StackTrace, false);
        }
        public static bool ShowPassword(cnChildForm ucParent, string header, string content, string detail, bool hascancel)
        {
            TaskDialog td = new TaskDialog
            {
                MaxWidth = 340,
                HasPassword = true,
                HasCancel = hascancel,
                TaskDialogButton = TaskDialogButton.Ok,
                DefaultResult = TaskDialogResult.None,
                HeaderIcon = TaskDialogIcon.Key,
                Header = header == null ? "ALERTA DEL SISTEMA" : header,
                Content = content,
                Detail = detail,
                SystemSound = TaskDialogSound.Exclamation,
                ToggleButtonTexts = new TaskDialogToggleButtonTexts { ExpandText = "Ver Detalle de la Alerta", CollapseText = "Ocultar Detalle de la Alerta" }
            };
            TaskDialogWindow window = td.TaskDialogWindow;
            td.DialogType = TaskDialogType.Password;
            //FALTA CONTROLAR SI EL USUARIO QUE SACA EL CARTEL TIENE LOS PERMISOS NECESARIOS
            //SU USERLEVELID EN ESTE PROGRAMA DEBE SER IGUAL O MENOR QUE ALERTUSERLEVELID QUE
            //ES DONDE ESTABLECEMOS EL NIVEL DE SUPERVICION QUE TENDRA EL FORMULARIO
            //TAMBIEN DEFINIMOS SI GRABAMOS O NO ESTA ALERTA
            //IMPLEMENTAR CONTROL DE USARIO Y GRABACION DE LA ALERTA
            //TENER EN CUENTA QUE EL MENSAJE DE LA ALERTA DEBE CONTENER TODOS LOS DATOS NECESARIOS
            //PARA QUE AL GRABARLA SABER DESDE QUE PANTALLA OCURRIO, EN CASO DE LA AUOTIZACION
            //DE UNA FACTURA EL MENSAJE DEBERA CONTENER LOS DATOS IMPORTANTE DE LA MISMA, COMO
            //TAMBIEN FECHA, HORA Y USUARIO QUE DESBLOQUEO
            //WINLOGON DEBERA DEBOLVER EL USERNAME Y USERLEVELID DEL USUARIO QUE DESBLOQUEO
            if (ucParent != null)
            {
                td.MenuID = ucParent.MenuID;
                td.AlertUserLevelID = ucParent._AlertUserLevelID;
                td.AlertSaveMessage = ucParent._AlertSaveMessage;
            }
            window.IsCloseButtonEnabled = false;
            window.ParentWindow = Application.Current.MainWindow;
            window.Title = System.Configuration.ConfigurationManager.AppSettings["appname"];
            window.ShowDialog();
            return (bool)window.DialogResult;
        }
        #endregion

        #region Static ShowEventHandler
        public static void ShowEventHandler(string message, Exception exception)
        {
            if(!String.IsNullOrEmpty(message))
                ShowWarning(null, message, null);
            else
                ShowException(string.Format("Ha Ocurrido un Error Inesperado", exception.GetType().Name), exception);
        }
        #endregion

        #endregion

        #region Instance Methods

        /// <summary>
        ///     Displays a Task Dialog TaskDialogWindow
        /// </summary>
        public TaskDialogResult Show()
        {
            try
            {
                if (ParentWindow != null && ParentWindowHandle == IntPtr.Zero)
                    ParentWindowHandle = new WindowInteropHelper(ParentWindow).Handle;

                TaskDialogWindow.ParentWindow = ParentWindow;
                TaskDialogWindow.ParentWindowHandle = ParentWindowHandle;

                if (TaskDialogWindow.IsModal)
                    TaskDialogWindow.ShowDialog();
                else
                    TaskDialogWindow.Show();
            }
            catch (InvalidOperationException)
            {
                // this exception happens when we try to call ShowDialog on a window that has been shown then closed.
                throw new TaskDialogException(
                    "Cannot set Visibility or call Show after window has closed\n" +
                    "You must create a new instance of the taskDialog class for each call to the 'Show' method"
                    );
            }

            return Result;
        }


        /// <summary>
        ///     Raise the WindowInitialized event
        /// </summary>
        internal void OnWindowInitialized()
        {
            SetDialogTag(DialogType.ToString());
            Button b1 = this.GetTemplateChild("PART_Button1") as Button;
            if (b1 != null)
                b1.PreviewKeyDown += OnButtonPreviewKeyDown;
            Button b2 = this.GetTemplateChild("PART_Button2") as Button;
            if (b2 != null)
                b2.PreviewKeyDown += OnButtonPreviewKeyDown;
            Button b3 = this.GetTemplateChild("PART_Button3") as Button;
            if (b3 != null)
                b3.PreviewKeyDown += OnButtonPreviewKeyDown;

            switch (DefaultResult)
            {
                case TaskDialogResult.None:
                case TaskDialogResult.Button1:
                case TaskDialogResult.Ok:
                case TaskDialogResult.Yes:
                    if (Button1Visibility == Visibility.Visible && b1 != null)
                        Focus(b1);
                    break;

                case TaskDialogResult.Button2:
                case TaskDialogResult.No:
                    if (Button2Visibility == Visibility.Visible && b2 != null)
                        Focus(b2);
                    break;

                case TaskDialogResult.Button3:
                case TaskDialogResult.Cancel:
                    if (Button3Visibility == Visibility.Visible && b3 != null)
                        Focus(b3);
                    break;
            }
            TaskDialogEventHandler eh;
            lock (this)
                eh = WindowInitialized;

            if (eh != null)
                eh(this, new TaskDialogEventArgs { Window = this.TaskDialogWindow });
        }

        /// <summary>
        ///     set the focus to the default button when the window is first shown
        /// </summary>
        /// <remarks>
        ///     Nasty Hack to set focus as setting the focus before the window is shown doesn't work
        /// </remarks>
        /// <param name="element"></param>
        private static void Focus(UIElement element)
        {
            ThreadPool.QueueUserWorkItem(
                delegate (object foo)
                {
                    int count = 10; // loop a maximum of 10 times
                    UIElement uiElement = (UIElement)foo;
                    IInputElement inputElement = null;
                    while (count-- > 0)
                    {
                        Thread.Sleep(10);   // wait a 1/10 of a second
                        uiElement.Dispatcher.Invoke(DispatcherPriority.Normal,
                                             (Action)delegate
                                                      {
                                                          // set focus on the UI thread
                                                          uiElement.Focus();
                                                          inputElement = Keyboard.Focus(uiElement);
                                                      });
                        if (ReferenceEquals(uiElement, inputElement))
                            break;

                    }
                }, element);
        }

        private static void OnButtonPreviewKeyDown(object sender, KeyEventArgs e)
        {
            FocusNavigationDirection direction;
            switch (e.Key)
            {
                case Key.Up:
                case Key.Left:
                    direction = FocusNavigationDirection.Left;
                    e.Handled = true;
                    break;

                case Key.Down:
                case Key.Right:
                    direction = FocusNavigationDirection.Right;
                    e.Handled = true;
                    break;

                default:
                    return;
            }
            TraversalRequest request = new TraversalRequest(direction);
            UIElement focused = Keyboard.FocusedElement as UIElement;
            if (focused != null)
                focused.MoveFocus(request);
        }

        #endregion

        #region CLR Properties
        /// <summary>
        ///     the TaskDialogWindow for the control
        /// </summary>
        public TaskDialogWindow TaskDialogWindow { get; private set; }
        /// <summary>
        ///     Get or Set the TaskDialogWindow that is the Parent of the TaskDialog
        /// </summary>
        public Window ParentWindow { get; set; }
        /// <summary>
        ///     Get or Set the TaskDialogWindow Handle that is the Parent of the TaskDialog
        /// </summary>
        public IntPtr ParentWindowHandle { get; set; }
        /// <summary>
        ///     The result of a button click on the Task Dialog
        /// </summary>
        public TaskDialogResult Result { get; private set; }
        /// <summary>
        ///     Get or Set the SystemSound property
        /// </summary>
        public TaskDialogSound SystemSound { get; set; }

        public TaskDialogType DialogType { get; set; }
        /// <summary>
        ///     Get or Set the TopMost property
        /// </summary>
        public InteropWindowZOrder TopMost
        {
            get { return _topMost; }
            set
            {
                _topMost = value;
                if (TaskDialogWindow != null)
                    TaskDialogWindow.SetWindowTopMost(value);
            }
        }

        #region DefaultResult
        /// <summary>
        /// Gets or sets the DefaultResult property.
        /// </summary>
        public TaskDialogResult DefaultResult
        {
            get { return _defaultResult; }
            set
            {
                if (_defaultResult != value)
                {
                    _defaultResult = value;
                    OnDefaultResultChanged(value);
                }
            }
        }
        private void OnDefaultResultChanged(TaskDialogResult result)
        {
            switch (result)
            {
                case TaskDialogResult.None:
                    IsButton1Default = false;
                    IsButton2Default = false;
                    IsButton3Default = false;
                    break;

                case TaskDialogResult.Ok:
                case TaskDialogResult.Yes:
                    if (TaskDialogButton == TaskDialogButton.Custom)
                        return;

                    IsButton1Default = true;
                    break;

                case TaskDialogResult.Cancel:
                case TaskDialogResult.No:
                    if (TaskDialogButton == TaskDialogButton.Custom)
                        return;

                    if (TaskDialogButton == TaskDialogButton.YesNoCancel)
                        IsButton3Default = true;
                    else
                        IsButton2Default = true;
                    break;

                case TaskDialogResult.Button1:
                    if (TaskDialogButton != TaskDialogButton.Custom)
                        return;

                    IsButton1Default = true;
                    break;

                case TaskDialogResult.Button2:
                    if (TaskDialogButton != TaskDialogButton.Custom)
                        return;

                    IsButton2Default = true;
                    break;

                case TaskDialogResult.Button3:
                    if (TaskDialogButton != TaskDialogButton.Custom)
                        return;

                    IsButton3Default = true;
                    break;
            }
        }

        #endregion
        #endregion

        #region CommandBindings

        /// <summary>
        ///     Setup the command bindings for the 3 buttons
        /// </summary>
        private void SetUpButtonCommandBindings()
        {
            // Button1
            CommandBinding b = new CommandBinding(TaskDialogCommands.Button1);
            b.CanExecute += ((sender, e) => e.CanExecute = IsButton1Enabled);
            b.Executed += ((sender, e) =>
            {
                switch (TaskDialogButton)
                {
                    case TaskDialogButton.Ok:
                    case TaskDialogButton.OkCancel:
                        Result = TaskDialogResult.Ok;
                        break;

                    case TaskDialogButton.YesNo:
                    case TaskDialogButton.YesNoCancel:
                        Result = TaskDialogResult.Yes;
                        break;

                    case TaskDialogButton.Custom:
                        Result = TaskDialogResult.Button1;
                        break;
                }
                TaskDialogWindow.Close();
            });

            this.CommandBindings.Add(b);


            // Button2
            b = new CommandBinding(TaskDialogCommands.Button2);
            b.CanExecute += ((sender, e) => e.CanExecute = IsButton2Enabled);
            b.Executed += ((sender, e) =>
            {
                switch (TaskDialogButton)
                {
                    case TaskDialogButton.OkCancel:
                        Result = TaskDialogResult.Cancel;
                        break;

                    case TaskDialogButton.YesNo:
                    case TaskDialogButton.YesNoCancel:
                        Result = TaskDialogResult.No;
                        break;

                    case TaskDialogButton.Custom:
                        Result = TaskDialogResult.Button2;
                        break;
                }
                TaskDialogWindow.Close();
            });

            this.CommandBindings.Add(b);


            // Button3
            b = new CommandBinding(TaskDialogCommands.Button3);
            b.CanExecute += ((sender, e) => e.CanExecute = IsButton3Enabled);
            b.Executed += ((sender, e) =>
            {
                switch (TaskDialogButton)
                {
                    case TaskDialogButton.YesNoCancel:
                        Result = TaskDialogResult.Cancel;
                        break;

                    case TaskDialogButton.Custom:
                        Result = TaskDialogResult.Button3;
                        break;
                }
                TaskDialogWindow.Close();
            });

            this.CommandBindings.Add(b);
        }
        #endregion

        #region Dependency properties

        #region Header Properties
        protected override void OnHeaderTemplateSelectorChanged(DataTemplateSelector oldHeaderTemplateSelector, DataTemplateSelector newHeaderTemplateSelector)
        {
            base.OnHeaderTemplateSelectorChanged(oldHeaderTemplateSelector, newHeaderTemplateSelector);
            if (newHeaderTemplateSelector == null)
                HeaderTemplateSelector = new HeaderDataTemplateSelector();  // reset the selector
        }

        #region HasPassword

        /// <summary>
        /// HasPassword Dependency Property
        /// </summary>
        public static readonly DependencyProperty HasPasswordProperty =
            DependencyProperty.Register("HasPassword", typeof(bool), typeof(TaskDialog),
                new FrameworkPropertyMetadata(false));
        public bool HasPassword
        {
            get { return (bool)GetValue(HasPasswordProperty); }
            set { SetValue(HasPasswordProperty, value); }
        }

        #endregion

        #region HasCancel

        /// <summary>
        /// HasCancel Dependency Property
        /// </summary>
        public static readonly DependencyProperty HasCancelProperty =
            DependencyProperty.Register("HasCancel", typeof(bool), typeof(TaskDialog),
                new FrameworkPropertyMetadata(true));
        public bool HasCancel
        {
            get { return (bool)GetValue(HasCancelProperty); }
            set { SetValue(HasCancelProperty, value); }
        }

        #endregion

        #region HeaderIcon

        /// <summary>
        /// HeaderIcon Dependency Property
        /// </summary>
        public static readonly DependencyProperty HeaderIconProperty =
            DependencyProperty.Register("HeaderIcon", typeof(TaskDialogIcon), typeof(TaskDialog),
                new FrameworkPropertyMetadata(TaskDialogIcon.None, new PropertyChangedCallback(OnHeaderIconChanged)));

        /// <summary>
        /// Gets or sets the HeaderIcon property.  This dependency property 
        /// indicates the icon to display on the task dialog.
        /// </summary>
        public TaskDialogIcon HeaderIcon
        {
            get { return (TaskDialogIcon)GetValue(HeaderIconProperty); }
            set { SetValue(HeaderIconProperty, value); }
        }

        /// <summary>
        /// Handles changes to the HeaderIcon property.
        /// </summary>
        private static void OnHeaderIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((TaskDialog)d).OnHeaderIconChanged(e);
        }

        /// <summary>
        /// Provides derived classes an opportunity to handle changes to the HeaderIcon property.
        /// </summary>
        private void OnHeaderIconChanged(DependencyPropertyChangedEventArgs e)
        {
            //string uri = null;
            //switch ((TaskDialogIcon)e.NewValue)
            //{
            //    case TaskDialogIcon.None:
            //        SetHeaderIconImage(null);
            //        HasHeaderIcon = false;
            //        return;

            //    case TaskDialogIcon.Information:
            //        uri = "pack://application:,,,/Wpf256;Component/Resources/Images/TaskDialog/Information32.png";
            //        break;
            //    case TaskDialogIcon.Warning:
            //        uri = "pack://application:,,,/Wpf256;Component/Resources/Images/TaskDialog/Warning32.png";
            //        break;
            //    case TaskDialogIcon.Error:
            //        uri = "pack://application:,,,/Wpf256;Component/Resources/Images/TaskDialog/Stop32.png";
            //        break;
            //    case TaskDialogIcon.Question:
            //        uri = "pack://application:,,,/Wpf256;Component/Resources/Images/TaskDialog/Question32.png";
            //        break;
            //    case TaskDialogIcon.Shield:
            //        uri = "pack://application:,,,/Wpf256;Component/Resources/Images/TaskDialog/Shield32.png";
            //        break;
            //}
            //if (uri != null)
            //{
            //    BitmapImage bitmapImage = new BitmapImage(new Uri(uri));
            //    HasHeaderIcon = true;
            //    SetHeaderIconImage(bitmapImage);
            //}
            HasHeaderIcon = true;
            switch ((TaskDialogIcon)e.NewValue)
            {
                case TaskDialogIcon.None:
                    SetHeaderIconImage(null);
                    HasHeaderIcon = false;
                    return;
                case TaskDialogIcon.Information:
                    SetHeaderIconImage(ImageHelper.BitmapToImageSource(Wpf256.Properties.Resources.Information32));
                    break;
                case TaskDialogIcon.Warning:
                    SetHeaderIconImage(ImageHelper.BitmapToImageSource(Wpf256.Properties.Resources.Warning32));
                    break;
                case TaskDialogIcon.Error:
                    SetHeaderIconImage(ImageHelper.BitmapToImageSource(Wpf256.Properties.Resources.Stop32));
                    break;
                case TaskDialogIcon.Question:
                    SetHeaderIconImage(ImageHelper.BitmapToImageSource(Wpf256.Properties.Resources.Question32));
                    break;
                case TaskDialogIcon.Shield:
                    SetHeaderIconImage(ImageHelper.BitmapToImageSource(Wpf256.Properties.Resources.Shield32));
                    break;
                case TaskDialogIcon.Key:
                    SetHeaderIconImage(ImageHelper.BitmapToImageSource(Wpf256.Properties.Resources.Key32));
                    break;
            }
        }

        #region HeaderIconImage

        /// <summary>
        /// HeaderIconImage Read-Only Dependency Property
        /// </summary>
        private static readonly DependencyPropertyKey HeaderIconImagePropertyKey
            = DependencyProperty.RegisterReadOnly("HeaderIconImage", typeof(ImageSource), typeof(TaskDialog),
                new FrameworkPropertyMetadata(null));

        public static readonly DependencyProperty HeaderIconImageProperty
            = HeaderIconImagePropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the HeaderIconImage property. 
        /// </summary>
        public ImageSource HeaderIconImage
        {
            get { return (ImageSource)GetValue(HeaderIconImageProperty); }
        }

        /// <summary>
        /// Provides a secure method for setting the HeaderIconImage property.  
        /// </summary>
        /// <param name="value">The new value for the property.</param>
        private void SetHeaderIconImage(ImageSource value)
        {
            SetValue(HeaderIconImagePropertyKey, value);
        }

        #endregion
        #endregion
        #region HasHeaderIcon

        /// <summary>
        /// HasHeaderIcon Dependency Property
        /// </summary>
        public static readonly DependencyProperty HasHeaderIconProperty =
            DependencyProperty.Register("HasHeaderIcon", typeof(bool), typeof(TaskDialog),
                new FrameworkPropertyMetadata(false));

        /// <summary>
        /// Gets or sets the HasHeaderIcon property. 
        /// </summary>
        public bool HasHeaderIcon
        {
            get { return (bool)GetValue(HasHeaderIconProperty); }
            set { SetValue(HasHeaderIconProperty, value); }
        }

        #endregion
        #endregion
        #region Content Properties
        protected override void OnContentTemplateSelectorChanged(DataTemplateSelector oldContentTemplateSelector, DataTemplateSelector newContentTemplateSelector)
        {
            base.OnContentTemplateSelectorChanged(oldContentTemplateSelector, newContentTemplateSelector);
            if (newContentTemplateSelector == null)
                ContentTemplateSelector = new ContentDataTemplateSelector();    // reset the selector
        }
        #endregion
        #region Detail Properties
        #region Detail

        /// <summary>
        /// Detail Dependency Property
        /// </summary>
        public static readonly DependencyProperty DetailProperty =
            DependencyProperty.Register("Detail", typeof(object), typeof(TaskDialog),
                new FrameworkPropertyMetadata(null, new PropertyChangedCallback(OnDetailChanged)));

        private static void OnDetailChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((TaskDialog)d).HasDetail = (e.NewValue != null);
        }

        /// <summary>
        /// Gets or sets the Detail property.  This dependency property 
        /// indicates the Detail text to render.
        /// </summary>
        public object Detail
        {
            get { return GetValue(DetailProperty); }
            set { SetValue(DetailProperty, value); }
        }

        #endregion
        #region DetailTemplate

        /// <summary>
        /// DetailTemplate Dependency Property
        /// </summary>
        public static readonly DependencyProperty DetailTemplateProperty =
            DependencyProperty.Register("DetailTemplate", typeof(DataTemplate), typeof(TaskDialog),
                new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets or sets the DetailTemplate property.  This dependency property 
        /// indicates the Datatemplate for the Detail property.
        /// </summary>
        public DataTemplate DetailTemplate
        {
            get { return (DataTemplate)GetValue(DetailTemplateProperty); }
            set { SetValue(DetailTemplateProperty, value); }
        }

        #endregion
        #region DetailTemplateSelector

        /// <summary>
        /// DetailTemplateSelector Dependency Property
        /// </summary>
        public static readonly DependencyProperty DetailTemplateSelectorProperty =
            DependencyProperty.Register("DetailTemplateSelector", typeof(DataTemplateSelector), typeof(TaskDialog),
                new FrameworkPropertyMetadata(null, new PropertyChangedCallback(OnDetailTemplateSelectorChanged)));

        private static void OnDetailTemplateSelectorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((TaskDialog)d).OnDetailTemplateSelectorChanged((DataTemplateSelector)e.NewValue);
        }

        private void OnDetailTemplateSelectorChanged(DataTemplateSelector newDetailTemplateSelector)
        {
            if (newDetailTemplateSelector == null)
                DetailTemplateSelector = new DetailDataTemplateSelector(); // reset the selector
        }

        /// <summary>
        /// Gets or sets the DetailTemplateSelector property.  This dependency property 
        /// indicates the DataTemplateSelector for the Detail property.
        /// </summary>
        public DataTemplateSelector DetailTemplateSelector
        {
            get { return (DataTemplateSelector)GetValue(DetailTemplateSelectorProperty); }
            set { SetValue(DetailTemplateSelectorProperty, value); }
        }

        #endregion
        #region HasDetail

        /// <summary>
        /// HasDetail Dependency Property
        /// </summary>
        public static readonly DependencyProperty HasDetailProperty =
            DependencyProperty.Register("HasDetail", typeof(bool), typeof(TaskDialog),
                new FrameworkPropertyMetadata(false));

        /// <summary>
        /// Gets or sets the HasDetail property.  This dependency property 
        /// indicateswhether the Task Dialog can expand to show more detail.
        /// </summary>
        public bool HasDetail
        {
            get { return (bool)GetValue(HasDetailProperty); }
            set { SetValue(HasDetailProperty, value); }
        }

        #endregion
        #endregion
        #region Footer Properties
        #region Footer

        /// <summary>
        /// Footer Dependency Property
        /// </summary>
        public static readonly DependencyProperty FooterProperty =
            DependencyProperty.Register("Footer", typeof(object), typeof(TaskDialog),
                new FrameworkPropertyMetadata(null, new PropertyChangedCallback(OnFooterChanged)));

        private static void OnFooterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((TaskDialog)d).SetHasFooter(e.NewValue != null);
        }

        /// <summary>
        /// Gets or sets the Footer property.  This dependency property 
        /// indicates the Footer text to render.
        /// </summary>
        public object Footer
        {
            get { return GetValue(FooterProperty); }
            set { SetValue(FooterProperty, value); }
        }

        #endregion
        #region FooterTemplate

        /// <summary>
        /// FooterTemplate Dependency Property
        /// </summary>
        public static readonly DependencyProperty FooterTemplateProperty =
            DependencyProperty.Register("FooterTemplate", typeof(DataTemplate), typeof(TaskDialog),
                new FrameworkPropertyMetadata(null));

        /// <summary>
        /// Gets or sets the FooterTemplate property.  This dependency property 
        /// indicates the Datatemplate for the Footer.
        /// </summary>
        public DataTemplate FooterTemplate
        {
            get { return (DataTemplate)GetValue(FooterTemplateProperty); }
            set { SetValue(FooterTemplateProperty, value); }
        }

        #endregion
        #region FooterTemplateSelector

        /// <summary>
        /// FooterTemplateSelector Dependency Property
        /// </summary>
        public static readonly DependencyProperty FooterTemplateSelectorProperty =
            DependencyProperty.Register("FooterTemplateSelector", typeof(DataTemplateSelector), typeof(TaskDialog),
                new FrameworkPropertyMetadata(null, new PropertyChangedCallback(OnFooterTemplateSelectorChanged)));


        private static void OnFooterTemplateSelectorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((TaskDialog)d).OnFooterTemplateSelectorChanged((DataTemplateSelector)e.NewValue);
        }

        private void OnFooterTemplateSelectorChanged(DataTemplateSelector newFooterTemplateSelector)
        {
            if (newFooterTemplateSelector == null)
                FooterTemplateSelector = new FooterDataTemplateSelector(); // reset the selector
        }
        /// <summary>
        /// Gets or sets the FooterTemplateSelector property.  This dependency property 
        /// indicates the DataTmplateSelector for the Footer property.
        /// </summary>
        public DataTemplateSelector FooterTemplateSelector
        {
            get { return (DataTemplateSelector)GetValue(FooterTemplateSelectorProperty); }
            set { SetValue(FooterTemplateSelectorProperty, value); }
        }

        #endregion


        #region FooterIcon

        /// <summary>
        /// Footer HeaderIcon Dependency Property
        /// </summary>
        public static readonly DependencyProperty FooterIconProperty =
            DependencyProperty.Register("FooterIcon", typeof(TaskDialogIcon), typeof(TaskDialog),
                new FrameworkPropertyMetadata(TaskDialogIcon.None, new PropertyChangedCallback(OnFooterIconChanged)));

        /// <summary>
        /// Gets or sets the Footer HeaderIcon property.  This dependency property 
        /// indicates the Footer icon to display on the task dialog.
        /// </summary>
        public TaskDialogIcon FooterIcon
        {
            get { return (TaskDialogIcon)GetValue(FooterIconProperty); }
            set { SetValue(FooterIconProperty, value); }
        }

        /// <summary>
        /// Handles changes to the HeaderIcon property.
        /// </summary>
        private static void OnFooterIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((TaskDialog)d).OnFooterIconChanged(e);
        }

        /// <summary>
        /// Provides derived classes an opportunity to handle changes to the Footer HeaderIcon property.
        /// </summary>
        private void OnFooterIconChanged(DependencyPropertyChangedEventArgs e)
        {
            switch ((TaskDialogIcon)e.NewValue)
            {
                case TaskDialogIcon.None:
                    SetFooterIconImage(null);
                    return;
                case TaskDialogIcon.Information:
                    SetFooterIconImage(ImageHelper.BitmapToImageSource(Wpf256.Properties.Resources.Information16));
                    break;
                case TaskDialogIcon.Warning:
                    SetFooterIconImage(ImageHelper.BitmapToImageSource(Wpf256.Properties.Resources.Warning16));
                    break;
                case TaskDialogIcon.Error:
                    SetFooterIconImage(ImageHelper.BitmapToImageSource(Wpf256.Properties.Resources.Stop16));
                    break;
                case TaskDialogIcon.Question:
                    SetFooterIconImage(ImageHelper.BitmapToImageSource(Wpf256.Properties.Resources.Question16));
                    break;
                case TaskDialogIcon.Shield:
                    SetFooterIconImage(ImageHelper.BitmapToImageSource(Wpf256.Properties.Resources.Shield16));
                    break;
            }
        }

        #region FooterIconImage

        /// <summary>
        /// FooterIconImage Read-Only Dependency Property
        /// </summary>
        private static readonly DependencyPropertyKey FooterIconImagePropertyKey
            = DependencyProperty.RegisterReadOnly("FooterIconImage", typeof(ImageSource), typeof(TaskDialog),
                new FrameworkPropertyMetadata((ImageSource)null));

        public static readonly DependencyProperty FooterIconImageProperty
            = FooterIconImagePropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the FooterIconImage property.
        /// </summary>
        public ImageSource FooterIconImage
        {
            get { return (ImageSource)GetValue(FooterIconImageProperty); }
        }

        /// <summary>
        /// Provides a secure method for setting the FooterIconImage property.  
        /// </summary>
        /// <param name="value">The new value for the property.</param>
        private void SetFooterIconImage(ImageSource value)
        {
            SetValue(FooterIconImagePropertyKey, value);
        }

        #endregion

        #endregion
        #region HasFooter

        /// <summary>
        /// HasFooter Read-Only Dependency Property
        /// </summary>
        private static readonly DependencyPropertyKey HasFooterPropertyKey
            = DependencyProperty.RegisterReadOnly("HasFooter", typeof(bool), typeof(TaskDialog),
                new FrameworkPropertyMetadata(false));

        public static readonly DependencyProperty HasFooterProperty
            = HasFooterPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the HasFooter property.
        /// </summary>
        public bool HasFooter
        {
            get { return (bool)GetValue(HasFooterProperty); }
        }

        /// <summary>
        /// Provides a secure method for setting the HasFooter property.  
        /// This dependency property indicates ....
        /// </summary>
        /// <param name="value">The new value for the property.</param>
        private void SetHasFooter(bool value)
        {
            SetValue(HasFooterPropertyKey, value);
        }

        #endregion
        #endregion

        #region Button Properties

        #region Button1Text
        /// Button1Text Dependency Property
        /// </summary>
        public static readonly DependencyProperty Button1TextProperty =
            DependencyProperty.Register("Button1Text", typeof(string), typeof(TaskDialog),
                new FrameworkPropertyMetadata("", OnButton1TextChanged, OnCoerceButton1Text));

        /// <summary>
        /// Gets or sets the Button1Text property.  This dependency property 
        /// indicates the text for Button 1.
        /// </summary>
        public string Button1Text
        {
            get { return (string)GetValue(Button1TextProperty); }
            set { SetValue(Button1TextProperty, value); }
        }

        /// <summary>
        /// Handles changes to the Button1Text property.
        /// </summary>
        private static void OnButton1TextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((TaskDialog)d).OnButton1TextChanged();
        }

        /// <summary>
        /// Provides derived classes an opportunity to handle changes to the Button1Text property.
        /// </summary>
        private void OnButton1TextChanged()
        {
            if (TaskDialogButton == TaskDialogButton.Custom)
            {
                if (Button1Text.Length > 0)
                    SetButton1Visibility(Visibility.Visible);
                else
                    SetButton1Visibility(Visibility.Collapsed);
                return;
            }
        }

        private static object OnCoerceButton1Text(DependencyObject d, object baseValue)
        {
            TaskDialog td = (TaskDialog)d;

            switch (td.TaskDialogButton)
            {
                case TaskDialogButton.Ok:
                case TaskDialogButton.OkCancel:
                    return "Ok";

                case TaskDialogButton.YesNo:
                case TaskDialogButton.YesNoCancel:
                    return "Si";

                default:
                    return baseValue;
            }
        }

        #endregion
        #region Button2Text

        /// <summary>
        /// Button2Text Dependency Property
        /// </summary>
        public static readonly DependencyProperty Button2TextProperty =
            DependencyProperty.Register("Button2Text", typeof(string), typeof(TaskDialog),
                new FrameworkPropertyMetadata("", OnButton2TextChanged, OnCoerceButton2Text));

        /// <summary>
        /// Gets or sets the Button2Text property.  This dependency property 
        /// indicates the text for Button 1.
        /// </summary>
        public string Button2Text
        {
            get { return (string)GetValue(Button2TextProperty); }
            set { SetValue(Button2TextProperty, value); }
        }

        /// <summary>
        /// Handles changes to the Button2Text property.
        /// </summary>
        private static void OnButton2TextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((TaskDialog)d).OnButton2TextChanged();
        }

        /// <summary>
        /// Provides derived classes an opportunity to handle changes to the Button2Text property.
        /// </summary>
        private void OnButton2TextChanged()
        {
            if (TaskDialogButton == TaskDialogButton.Custom)
            {
                if (Button2Text.Length > 0)
                {
                    SetButton2Visibility(Visibility.Visible);
                    // make sure button1 is visible
                    if (Button1Text.Length == 0)
                        Button1Text = "???";
                }
                else
                    SetButton2Visibility(Visibility.Collapsed);
                return;
            }
        }

        private static object OnCoerceButton2Text(DependencyObject d, object baseValue)
        {
            TaskDialog td = (TaskDialog)d;

            switch (td.TaskDialogButton)
            {
                case TaskDialogButton.YesNo:
                case TaskDialogButton.YesNoCancel:
                    return "No";

                case TaskDialogButton.OkCancel:
                    return "Cancelar";

                default:
                    return baseValue;
            }
        }

        #endregion
        #region Button3Text

        /// <summary>
        /// Button3Text Dependency Property
        /// </summary>
        public static readonly DependencyProperty Button3TextProperty =
            DependencyProperty.Register("Button3Text", typeof(string), typeof(TaskDialog),
                new FrameworkPropertyMetadata("", OnButton3TextChanged, OnCoerceButton3Text));


        /// <summary>
        /// Gets or sets the Button3Text property.  This dependency property 
        /// indicates the text for Button 1.
        /// </summary>
        public string Button3Text
        {
            get { return (string)GetValue(Button3TextProperty); }
            set { SetValue(Button3TextProperty, value); }
        }

        /// <summary>
        /// Handles changes to the Button3Text property.
        /// </summary>
        private static void OnButton3TextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((TaskDialog)d).OnButton3TextChanged();
        }

        /// <summary>
        /// Provides derived classes an opportunity to handle changes to the Button3Text property.
        /// </summary>
        private void OnButton3TextChanged()
        {
            if (TaskDialogButton == TaskDialogButton.Custom)
            {
                if (Button3Text.Length > 0)
                {
                    SetButton3Visibility(Visibility.Visible);
                    // make sure all the buttons are visible
                    if (Button1Text.Length == 0)
                        Button1Text = "???";

                    if (Button2Text.Length == 0)
                        Button2Text = "???";
                }
                else
                    SetButton3Visibility(Visibility.Collapsed);
                return;
            }
        }

        private static object OnCoerceButton3Text(DependencyObject d, object baseValue)
        {
            TaskDialog td = (TaskDialog)d;

            switch (td.TaskDialogButton)
            {
                case TaskDialogButton.YesNoCancel:
                    return "_Cancel";

                default:
                    return baseValue;
            }
        }

        #endregion

        #region DialogTag
        private static readonly DependencyPropertyKey DialogTagPropertyKey
            = DependencyProperty.RegisterReadOnly("DialogTag", typeof(string), typeof(TaskDialog),
                new FrameworkPropertyMetadata(TaskDialogType.Dialog.ToString()));

        public static readonly DependencyProperty DialogTagProperty
            = DialogTagPropertyKey.DependencyProperty;

        public string DialogTag
        {
            get { return (string)GetValue(DialogTagProperty); }
        }

        private void SetDialogTag(string value)
        {
            SetValue(DialogTagPropertyKey, value);
        }
        #endregion

        #region Button1Visibility

        /// <summary>
        /// Button1Visibility Read-Only Dependency Property
        /// </summary>
        private static readonly DependencyPropertyKey Button1VisibilityPropertyKey
            = DependencyProperty.RegisterReadOnly("Button1Visibility", typeof(Visibility), typeof(TaskDialog),
                new FrameworkPropertyMetadata(Visibility.Collapsed));

        public static readonly DependencyProperty Button1VisibilityProperty
            = Button1VisibilityPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the Button1Visibility property.  This dependency property 
        /// indicates the visibility of button1.
        /// </summary>
        public Visibility Button1Visibility
        {
            get { return (Visibility)GetValue(Button1VisibilityProperty); }
        }

        /// <summary>
        /// Provides a secure method for setting the Button1Visibility property.  
        /// This dependency property indicates the visibility of button1.
        /// </summary>
        /// <param name="value">The new value for the property.</param>
        private void SetButton1Visibility(Visibility value)
        {
            SetValue(Button1VisibilityPropertyKey, value);
        }

        #endregion
        #region Button2Visibility

        /// <summary>
        /// Button2Visibility Read-Only Dependency Property
        /// </summary>
        private static readonly DependencyPropertyKey Button2VisibilityPropertyKey
            = DependencyProperty.RegisterReadOnly("Button2Visibility", typeof(Visibility), typeof(TaskDialog),
                new FrameworkPropertyMetadata(Visibility.Collapsed));

        public static readonly DependencyProperty Button2VisibilityProperty
            = Button2VisibilityPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the Button2Visibility property.  This dependency property 
        /// indicates the visibility of button2.
        /// </summary>
        public Visibility Button2Visibility
        {
            get { return (Visibility)GetValue(Button2VisibilityProperty); }
        }

        /// <summary>
        /// Provides a secure method for setting the Button2Visibility property.  
        /// This dependency property indicates the visibility of button2.
        /// </summary>
        /// <param name="value">The new value for the property.</param>
        private void SetButton2Visibility(Visibility value)
        {
            SetValue(Button2VisibilityPropertyKey, value);
        }

        #endregion
        #region Button3Visibility

        /// <summary>
        /// Button3Visibility Read-Only Dependency Property
        /// </summary>
        private static readonly DependencyPropertyKey Button3VisibilityPropertyKey
            = DependencyProperty.RegisterReadOnly("Button3Visibility", typeof(Visibility), typeof(TaskDialog),
                new FrameworkPropertyMetadata(Visibility.Collapsed));

        public static readonly DependencyProperty Button3VisibilityProperty
            = Button3VisibilityPropertyKey.DependencyProperty;

        /// <summary>
        /// Gets the Button3Visibility property.  This dependency property 
        /// indicates the visibility of Button3.
        /// </summary>
        public Visibility Button3Visibility
        {
            get { return (Visibility)GetValue(Button3VisibilityProperty); }
        }

        /// <summary>
        /// Provides a secure method for setting the Button3Visibility property.  
        /// This dependency property indicates the visibility of Button3.
        /// </summary>
        /// <param name="value">The new value for the property.</param>
        private void SetButton3Visibility(Visibility value)
        {
            SetValue(Button3VisibilityPropertyKey, value);
        }

        #endregion

        #region IsButton1Default

        /// <summary>
        /// IsButton1Default Dependency Property
        /// </summary>
        internal static readonly DependencyProperty IsButton1DefaultProperty =
            DependencyProperty.Register("IsButton1Default", typeof(bool), typeof(TaskDialog),
                new FrameworkPropertyMetadata(false,
                    null, CoerceIsButton1DefaultValue));

        /// <summary>
        /// Gets or sets the IsButton1Default property.  This dependency property 
        /// indicates if button 1 is the default button.
        /// </summary>
        internal bool IsButton1Default
        {
            get { return (bool)GetValue(IsButton1DefaultProperty); }
            set { SetValue(IsButton1DefaultProperty, value); }
        }

        /// <summary>
        /// Coerces the IsButton1Default value.
        /// </summary>
        private static object CoerceIsButton1DefaultValue(DependencyObject d, object value)
        {
            TaskDialog td = (TaskDialog)d;
            bool isdef = (bool)value;

            if (isdef)
            {
                td.IsButton2Default = false;
                td.IsButton3Default = false;
            }
            return value;
        }

        #endregion
        #region IsButton2Default

        /// <summary>
        /// IsButton2Default Dependency Property
        /// </summary>
        internal static readonly DependencyProperty IsButton2DefaultProperty =
            DependencyProperty.Register("IsButton2Default", typeof(bool), typeof(TaskDialog),
                new FrameworkPropertyMetadata(false,
                    null, CoerceIsButton2DefaultValue));

        /// <summary>
        /// Gets or sets the IsButton2Default property.  This dependency property 
        /// indicates if button 2 is the default button.
        /// </summary>
        internal bool IsButton2Default
        {
            get { return (bool)GetValue(IsButton2DefaultProperty); }
            set { SetValue(IsButton2DefaultProperty, value); }
        }

        /// <summary>
        /// Coerces the IsButton2Default value.
        /// </summary>
        private static object CoerceIsButton2DefaultValue(DependencyObject d, object value)
        {
            TaskDialog td = (TaskDialog)d;
            bool isdef = (bool)value;

            if (isdef)
            {
                td.IsButton1Default = false;
                td.IsButton3Default = false;
            }
            return value;
        }

        #endregion
        #region IsButton3Default

        /// <summary>
        /// IsButton3Default Dependency Property
        /// </summary>
        internal static readonly DependencyProperty IsButton3DefaultProperty =
            DependencyProperty.Register("IsButton3Default", typeof(bool), typeof(TaskDialog),
                new FrameworkPropertyMetadata(false,
                    null, CoerceIsButton3DefaultValue));

        /// <summary>
        /// Gets or sets the IsButton3Default property.  This dependency property 
        /// indicates if button 3 is the default button.
        /// </summary>
        internal bool IsButton3Default
        {
            get { return (bool)GetValue(IsButton3DefaultProperty); }
            set { SetValue(IsButton3DefaultProperty, value); }
        }

        /// <summary>
        /// Coerces the IsButton3Default value.
        /// </summary>
        private static object CoerceIsButton3DefaultValue(DependencyObject d, object value)
        {
            TaskDialog td = (TaskDialog)d;
            bool isdef = (bool)value;

            if (isdef)
            {
                td.IsButton1Default = false;
                td.IsButton2Default = false;
            }
            return value;
        }

        #endregion

        #region IsButton1Enabled

        /// <summary>
        /// IsButton1Enabled Dependency Property
        /// </summary>
        public static readonly DependencyProperty IsButton1EnabledProperty =
            DependencyProperty.Register("IsButton1Enabled", typeof(bool), typeof(TaskDialog),
                new FrameworkPropertyMetadata(true));

        /// <summary>
        /// Gets or sets the IsButton1Enabled property.  This dependency property 
        /// indicates the enabled state of button 1.
        /// </summary>
        public bool IsButton1Enabled
        {
            get { return (bool)GetValue(IsButton1EnabledProperty); }
            set { SetValue(IsButton1EnabledProperty, value); }
        }

        #endregion
        #region IsButton2Enabled

        /// <summary>
        /// IsButton2Enabled Dependency Property
        /// </summary>
        public static readonly DependencyProperty IsButton2EnabledProperty =
            DependencyProperty.Register("IsButton2Enabled", typeof(bool), typeof(TaskDialog),
                new FrameworkPropertyMetadata(true));

        /// <summary>
        /// Gets or sets the IsButton1Enabled property.  This dependency property 
        /// indicates the enabled state of button 2.
        /// </summary>
        public bool IsButton2Enabled
        {
            get { return (bool)GetValue(IsButton2EnabledProperty); }
            set { SetValue(IsButton2EnabledProperty, value); }
        }

        #endregion
        #region IsButton3Enabled

        /// <summary>
        /// IsButton3Enabled Dependency Property
        /// </summary>
        public static readonly DependencyProperty IsButton3EnabledProperty =
            DependencyProperty.Register("IsButton3Enabled", typeof(bool), typeof(TaskDialog),
                new FrameworkPropertyMetadata(true));

        /// <summary>
        /// Gets or sets the IsButton1Enabled property.  This dependency property 
        /// indicates the enabled state of button 3.
        /// </summary>
        public bool IsButton3Enabled
        {
            get { return (bool)GetValue(IsButton3EnabledProperty); }
            set { SetValue(IsButton3EnabledProperty, value); }
        }

        #endregion

        #endregion

        #region TaskDialogButton

        /// <summary>
        /// TaskDialogButton Dependency Property
        /// </summary>
        public static readonly DependencyProperty TaskDialogButtonsProperty =
            DependencyProperty.Register("TaskDialogButton", typeof(TaskDialogButton), typeof(TaskDialog),
                new FrameworkPropertyMetadata(TaskDialogButton.None,
                    new PropertyChangedCallback(OnTaskDialogButtonsChanged)));

        /// <summary>
        /// Gets or sets the TaskDialogButton property.  This dependency property 
        /// indicates the Buttons to show on the Task Dialog.
        /// </summary>
        public TaskDialogButton TaskDialogButton
        {
            get { return (TaskDialogButton)GetValue(TaskDialogButtonsProperty); }
            set { SetValue(TaskDialogButtonsProperty, value); }
        }

        /// <summary>
        /// Handles changes to the TaskDialogButton property.
        /// </summary>
        private static void OnTaskDialogButtonsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((TaskDialog)d).OnTaskDialogButtonsChanged(e);
        }

        /// <summary>
        /// Provides derived classes an opportunity to handle changes to the TaskDialogButton property.
        /// </summary>
        private void OnTaskDialogButtonsChanged(DependencyPropertyChangedEventArgs e)
        {
            Result = TaskDialogResult.None;
            switch ((TaskDialogButton)e.NewValue)
            {
                case TaskDialogButton.Custom:
                    SetButton1Visibility(Button1Text.Length > 0 ? Visibility.Visible : Visibility.Collapsed);
                    SetButton2Visibility(Button2Text.Length > 0 ? Visibility.Visible : Visibility.Collapsed);
                    SetButton3Visibility(Button3Text.Length > 0 ? Visibility.Visible : Visibility.Collapsed);
                    break;

                case TaskDialogButton.None:
                    SetButton1Visibility(Visibility.Collapsed);
                    SetButton2Visibility(Visibility.Collapsed);
                    SetButton3Visibility(Visibility.Collapsed);
                    break;

                case TaskDialogButton.Ok:
                    Button1Text = "Ok";
                    SetButton1Visibility(Visibility.Visible);
                    SetButton2Visibility(Visibility.Collapsed);
                    SetButton3Visibility(Visibility.Collapsed);
                    break;

                case TaskDialogButton.OkCancel:
                    Button1Text = "Ok";
                    Button2Text = "Cancelar";
                    SetButton1Visibility(Visibility.Visible);
                    SetButton2Visibility(Visibility.Visible);
                    SetButton3Visibility(Visibility.Collapsed);
                    break;

                case TaskDialogButton.YesNo:
                    Button1Text = "Si";
                    Button2Text = "No";
                    SetButton1Visibility(Visibility.Visible);
                    SetButton2Visibility(Visibility.Visible);
                    SetButton3Visibility(Visibility.Collapsed);
                    break;

                case TaskDialogButton.YesNoCancel:
                    Button1Text = "_Yes";
                    Button2Text = "_No";
                    Button3Text = "_Cancel";
                    SetButton1Visibility(Visibility.Visible);
                    SetButton2Visibility(Visibility.Visible);
                    SetButton3Visibility(Visibility.Visible);
                    break;
            }
        }

        #endregion

        #region IsExpanded

        /// <summary>
        /// IsExpanded Dependency Property
        /// </summary>
        public static readonly DependencyProperty IsExpandedProperty =
            DependencyProperty.Register("IsExpanded", typeof(bool), typeof(TaskDialog),
                new FrameworkPropertyMetadata(false, new PropertyChangedCallback(OnIsExpandedChanged)));

        private static void OnIsExpandedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            TaskDialog td = (TaskDialog)d;
            if (td.ToggleButtonTexts == null) return;
            td.ToggleButtonText = (bool)e.NewValue ? td.ToggleButtonTexts.CollapseText : td.ToggleButtonTexts.ExpandText;
        }

        /// <summary>
        /// Gets or sets the IsExpanded property.  This dependency property 
        /// indicates the state of teh Collapsable text region.
        /// </summary>
        public bool IsExpanded
        {
            get { return (bool)GetValue(IsExpandedProperty); }
            set { SetValue(IsExpandedProperty, value); }
        }

        #endregion
        #region ToggleButtonText

        /// <summary>
        /// ToggleButtonText Dependency Property
        /// </summary>
        internal static readonly DependencyProperty ToggleButtonTextProperty =
            DependencyProperty.Register("ToggleButtonText", typeof(string), typeof(TaskDialog),
                new FrameworkPropertyMetadata(null));


        /// <summary>
        /// Gets or sets the ToggleButtonText property. 
        /// </summary>
        internal string ToggleButtonText
        {
            get { return (string)GetValue(ToggleButtonTextProperty); }
            set { SetValue(ToggleButtonTextProperty, value); }
        }

        #endregion
        #region ToggleButtonTexts

        /// <summary>
        /// ToggleButtonTexts Dependency Property
        /// </summary>
        public static readonly DependencyProperty ToggleButtonTextsProperty =
            DependencyProperty.Register("ToggleButtonTexts", typeof(TaskDialogToggleButtonTexts), typeof(TaskDialog),
                new FrameworkPropertyMetadata(null,
                    new PropertyChangedCallback(OnToggleButtonTextsChanged)));

        /// <summary>
        /// Gets or sets the ToggleButtonTexts property.  This dependency property 
        /// indicates the text captions for the toggle button when expanded and collapsed.
        /// </summary>
        public TaskDialogToggleButtonTexts ToggleButtonTexts
        {
            get { return (TaskDialogToggleButtonTexts)GetValue(ToggleButtonTextsProperty); }
            set { SetValue(ToggleButtonTextsProperty, value); }
        }

        /// <summary>
        /// Handles changes to the ToggleButtonTexts property.
        /// </summary>
        private static void OnToggleButtonTextsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((TaskDialog)d).OnToggleButtonTextsChanged(e);
        }

        /// <summary>
        /// Provides derived classes an opportunity to handle changes to the ToggleButtonTexts property.
        /// </summary>
        private void OnToggleButtonTextsChanged(DependencyPropertyChangedEventArgs e)
        {
            TaskDialogToggleButtonTexts t = (TaskDialogToggleButtonTexts)e.NewValue;
            ToggleButtonText = IsExpanded ? t.CollapseText : t.ExpandText;
        }

        #endregion

        #endregion

        #region Events
        public void OnClosing()
        {
            if (TaskDialogWindow.IsCloseButtonEnabled)
            {
                if (Result == TaskDialogResult.None)
                    Result = TaskDialogResult.Cancel;
            }
        }

        public void OnEscape()
        {
            if (TaskDialogWindow.IsCloseButtonEnabled)
            {
                TaskDialogWindow.Close();
            }
        }
        #endregion

        #region CustomMessage
        private static string[] CustomMessage(string Message)
        {
            string[] RetVal = new string[2];
            RetVal[0] = Message;
            RetVal[1] = "";
            if (RetVal[0].ToLower().Contains("while establishing a connection to sql server"))
            {
                RetVal[0] = "NO SE HA PODIDO ESTABLECER LA CONEXION CON EL SERVIDOR";
                RetVal[1] = "ERROR AL INTENTAR ACCEDER A LA BASE DE DATOS";
            }
            else
            {
                if (RetVal[0].ToLower().Contains("logon failure"))
                {
                    RetVal[0] = "EL NOMBRE DE USUARIO O SU CONTRASEÑA NO SON VALIDOS";
                    RetVal[1] = "ERROR AL INTENTAR INGRESAR A LA APLICACION";
                }
            }
            return RetVal;
        }
        #endregion

        #region Login
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            ValidCancel();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            ValidUserPass();
        }

        //public virtual void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.Key == Key.Return)
        //        ValidUserPass();
        //}

        //public void OnLoaded(object sender, RoutedEventArgs e)
        //{
        //    bcApplication._ShowLogin = true;
        //    NotifyCapsLock();
        //    var win = Window.GetWindow(this);
        //    win.KeyDown += HandleKeyPress;
        //    var txt = (Wpf256.CustomControls.ccLblTextBox)FindName("domain");
        //    if (txt != null)
        //        txt.Value = Environment.UserDomainName.ToUpper();
        //    txt = (Wpf256.CustomControls.ccLblTextBox)FindName("username");
        //    if (txt != null)
        //    {
        //        if (bcApplication._UserLog.Length > 0)
        //            txt.Value = bcApplication._UserLog;
        //        else
        //            txt.Value = Environment.UserName.ToUpper();
        //        if (bcApplication._UserLog == txt.Value.ToString())
        //            txt.IsEnabled = false;
        //        var txtPassword = (Wpf256.CustomControls.ccPasswordBox)FindName("Password");
        //        txtPassword.Value = "";
        //        txtPassword.Focus();
        //    }
        //}

        private void NotifyCapsLock()
        {
            var lbl = (TextBlock)FindName("lblCapsLock");
            if (Console.CapsLock)
            {
                lbl.Text = "EL BLOQUEO DE MAYUSCULAS ESTA ACTIVADO";
                Style style = this.FindResource("LoginCapsLockOn") as Style;
                lbl.Style = style;
            }
            else
            {
                lbl.Text = "Ingrese sus Credenciales de Windows para Acceder a la Aplicacion";
                Style style = this.FindResource("LoginCapsLockOff") as Style;
                lbl.Style = style;
            }
        }

        private void HandleKeyPress(object sender, KeyEventArgs e)
        {
            NotifyCapsLock();
        }

        public void ValidCancel()
        {
            //if (bcApplication._OpenForms > 0)
            //{
            //    string openforms = "Existe un Formulario Abierto";
            //    if (bcApplication._OpenForms > 1)
            //        openforms = "Existen " + bcApplication._OpenForms.ToString() + " Formularios Abiertos";
            //    if (Wpf256.CustomControls.TaskDialog.ShowNoYes(openforms, "Esta Seguro que Desea Abandonar la Aplicacion") == MessageBoxResult.Yes)
            //        DialogResult = false;
            //}
            //else
            //    DialogResult = false;
        }

        public void ValidUserPass()
        {
            var txtDomain = (Wpf256.CustomControls.ccLblTextBox)FindName("domain");
            var txtUserName = (Wpf256.CustomControls.ccLblTextBox)FindName("username");
            var txtPassword = (Wpf256.CustomControls.ccPasswordBox)FindName("Password");
            ADHelper ad = new ADHelper();
            //if (!bcApplication.DebugTesting)
            //{
            //    if (ad.AuthenticateUser(txtDomain.Value.ToString(),
            //          txtUserName.Value.ToString(), txtPassword.Value.ToString()))
            //    {
            //        bcApplication._UserLog = txtUserName.Value.ToString().Trim().ToUpper();
            //        DialogResult = true;
            //    }
            //    else
            //    {
            //        txtPassword.Value = "";
            //        txtPassword.Focus();
            //    }
            //}
            //else
            //{
            //    bcApplication._UserLog = txtUserName.Value.ToString().Trim().ToUpper();
            //    DialogResult = true;
            //}
        }
        #endregion
    }

    public class AutoMsgBox
    {
        #region AutoClossingMessageBox
        System.Threading.Timer _timeoutTimer;
        string _caption;
        System.Windows.Forms.DialogResult _result;
        System.Windows.Forms.DialogResult _timerResult;
        AutoMsgBox(string text, string caption, int timeout, System.Windows.Forms.MessageBoxButtons buttons = System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.DialogResult timerResult = System.Windows.Forms.DialogResult.None)
        {
            _caption = !String.IsNullOrEmpty(caption) ? caption: System.Configuration.ConfigurationManager.AppSettings["appname"];
            _timeoutTimer = new System.Threading.Timer(OnTimerElapsed,
                null, timeout, System.Threading.Timeout.Infinite);
            _timerResult = timerResult;
            using (_timeoutTimer)
                _result = System.Windows.Forms.MessageBox.Show(text, caption, buttons);
        }
        public static System.Windows.Forms.DialogResult Show(string text, string caption, int timeout, System.Windows.Forms.MessageBoxButtons buttons = System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.DialogResult timerResult = System.Windows.Forms.DialogResult.None)
        {
            return new AutoMsgBox(text, caption, timeout, buttons, timerResult)._result;
        }
        void OnTimerElapsed(object state)
        {
            IntPtr mbWnd = FindWindow("#32770", _caption); // lpClassName is #32770 for MessageBox
            if (mbWnd != IntPtr.Zero)
                SendMessage(mbWnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
            _timeoutTimer.Dispose();
            _result = _timerResult;
        }
        const int WM_CLOSE = 0x0010;
        [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
        static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Auto)]
        static extern IntPtr SendMessage(IntPtr hWnd, UInt32 Msg, IntPtr wParam, IntPtr lParam);
        #endregion
    }
}
