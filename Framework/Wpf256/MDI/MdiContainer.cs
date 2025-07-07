using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Collections.Generic;
using System.Windows.Input;
using Microsoft.Office.Interop.Excel;
using static System.Net.Mime.MediaTypeNames;
using System.Drawing.Imaging;
using Microsoft.Windows.Controls;

namespace Wpf256
{
    [ContentProperty("Children")]
    public class MdiContainer : UserControl
    {
        #region Constants

        /// <summary>
        /// Offset for iniial placement of window, and for cascade mode.
        /// </summary>
        const int WindowOffset = 25;
        const int MarginOffset = 25;

        #endregion

        #region Dependency Properties
        public static readonly DependencyProperty MenuProperty =
            DependencyProperty.Register("Menu", typeof(UIElement), typeof(MdiContainer),
            new UIPropertyMetadata(null, new PropertyChangedCallback(MenuValueChanged)));
        public static readonly DependencyProperty MdiLayoutProperty =
            DependencyProperty.Register("MdiLayout", typeof(MdiLayout), typeof(MdiContainer),
            new UIPropertyMetadata(MdiLayout.ArrangeIcons, new PropertyChangedCallback(MdiLayoutValueChanged)));
        #endregion

        #region Property Accessors

        /// <summary>
        /// Gets or sets the container theme.
        /// The default is determined by the operating system.
        /// This is a dependency property.
        /// </summary>
        /// <value>The container theme.</value>
        //////////public ThemeType Theme
        //////////{
        //////////    get { return (ThemeType)GetValue(ThemeProperty); }
        //////////    set { SetValue(ThemeProperty, value); }
        //////////}

        /// <summary>
        /// Gets or sets the element to display as menu.
        /// Window buttons in maximized mode will be on the same level.
        /// This is a dependency property.
        /// </summary>
        /// <value>The container theme.</value>
        public UIElement Menu
        {
            get { return (UIElement)GetValue(MenuProperty); }
            set { SetValue(MenuProperty, value); }
        }

        /// <summary>
        /// Gets or sets the element to display as menu.
        /// Window buttons in maximized mode will be on the same level.
        /// This is a dependency property.
        /// </summary>
        /// <value>The container theme.</value>
        public MdiLayout MdiLayout
        {
            get { return (MdiLayout)GetValue(MdiLayoutProperty); }
            set { SetValue(MdiLayoutProperty, value); }
        }

        /// <summary>
        /// Gets correct canvas height for internal usage.
        /// </summary>
        internal double InnerHeight
        {
            get { return ActualHeight - _topPanel.ActualHeight; }
        }

        #endregion

        #region Member Declarations

        /// <summary>
        /// Gets or sets the child elements.
        /// </summary>
        /// <value>The child elements.</value>
        public ObservableCollection<MdiChild> Children { get; set; }

        private Canvas _windowCanvas;

        /// <summary>
        /// Contains user-specified element.
        /// </summary>
        private System.Windows.Controls.Border _menu;

        /// <summary>
        /// Contains window buttons in maximized mode.
        /// </summary>
        private System.Windows.Controls.Border _buttons;

        /// <summary>
        /// Container for _buttons and _menu.
        /// </summary>
        private Panel _topPanel;

        /// <summary>
        /// Offset for new window.
        /// </summary>
        private double _XwindowOffset;
        private double _YwindowOffset;

        /// <summary>
        /// Allows setting WindowState of all windows to Maximized.
        /// </summary>
        internal bool AllowWindowStateMax;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="MdiContainer"/> class.
        /// </summary>
        public MdiContainer()
        {
            Background = Brushes.DarkGray;
            Focusable = IsTabStop = false;

            Children = new ObservableCollection<MdiChild>();
            Children.CollectionChanged += Children_CollectionChanged;

            Grid gr = new Grid();
            gr.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            gr.RowDefinitions.Add(new RowDefinition());

            _topPanel = new DockPanel { Background = SystemColors.MenuBrush };
            _topPanel.Children.Add(_menu = new System.Windows.Controls.Border());
            DockPanel.SetDock(_menu, Dock.Left);
            _topPanel.Children.Add(_buttons = new System.Windows.Controls.Border());
            DockPanel.SetDock(_buttons, Dock.Right);
            _topPanel.SizeChanged += MdiContainer_SizeChanged;
            _topPanel.Children.Add(new UIElement());
            gr.Children.Add(_topPanel);

            ScrollViewer sv = new ScrollViewer
            {
                Content = _windowCanvas = new Canvas(),
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            };
            gr.Children.Add(sv);
            Grid.SetRow(sv, 1);
            Content = gr;

            //if (Environment.OSVersion.Version.Major > 5)
            //    ThemeValueChanged(this, new DependencyPropertyChangedEventArgs(ThemeProperty, Theme, ThemeType.Aero));
            //else
            //    ThemeValueChanged(this, new DependencyPropertyChangedEventArgs(ThemeProperty, Theme, ThemeType.Luna));

            //MouseDoubleClick += MdiContainer_MouseDoubleClick;

            Loaded += MdiContainer_Loaded;
            SizeChanged += MdiContainer_SizeChanged;
            KeyDown += new System.Windows.Input.KeyEventHandler(MdiContainer_KeyDown);
            AllowWindowStateMax = true;
        }
        #endregion

        #region MdiContainer_MouseDoubleClick
        private void MdiContainer_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (Children.Count == 0)
                    return;

                int index = 0, maxZindex = Panel.GetZIndex(Children[0]);
                for (int i = 0; i < Children.Count; i++)
                {
                    int zindex = Panel.GetZIndex(Children[i]);
                    if (zindex > maxZindex)
                    {
                        maxZindex = zindex;
                        index = i;
                    }
                }

                var mdi = (Wpf256.MdiForm)Children[index];
                if (mdi != null)
                {
                    string FormID = mdi.FormID;
                    string CtrlName = FormID.Substring(0, FormID.IndexOf('-'));
                    string IconName = mdi.IconName;
                    Wpf256.MdiChild mdiChild = Children[index];
                    var Con = (Wpf256.MdiContainer)mdiChild.FindName("cntMain");
                    if (Con != null)
                    {
                        if (mdiChild is MdiForm)
                        {
                            string HelpKeywordIndex = mdiChild.HelpKeywordIndex;
                            string PadMenu = HelpKeywordIndex.Substring(0, HelpKeywordIndex.IndexOf("_") - 1);
                            foreach (bcChildWindow chw in ControlsHelper.FindVisualChildren<bcChildWindow>(mdiChild))
                            {
                                int MenuID = chw.MenuID;
                                string MenuHeader = chw.Title;
                                Grid grd = (Grid)chw.FindName("grdChildWindow");
                                if (grd != null)
                                {
                                    foreach (FrameworkElement chf in ControlsHelper.FindVisualChildren<FrameworkElement>(grd))
                                    {
                                        if (chf is cnChildForm)
                                        {
                                            cnChildForm cn = (cnChildForm)chf;
                                            ucMenuTop.MenuEvent(Con, CtrlName, PadMenu,
                                                MenuHeader, cn.MenuID, cn.TemplateID,
                                                IconName, cn.MenuParameter);
                                            break;
                                        }
                                    }
                                }
                                break;
                            }
                        }
                    }
                }
            }
            catch { }
        }
        #endregion

        #region MdiContainer_KeyDown
        static void MdiContainer_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            MdiContainer mdiContainer = (MdiContainer)sender;
            if (mdiContainer.Children.Count < 2)
                return;
            switch (e.Key)
            {
                case Key.Tab:
                    if (e.KeyboardDevice.Modifiers == ModifierKeys.Control)
                    {
                        int minZindex = Panel.GetZIndex(mdiContainer.Children[0]);
                        foreach (MdiChild mdiChild in mdiContainer.Children)
                            if (Panel.GetZIndex(mdiChild) < minZindex)
                                minZindex = Panel.GetZIndex(mdiChild);
                        Panel.SetZIndex(mdiContainer.GetTopChild(), minZindex - 1);
                        mdiContainer.GetTopChild().Focus();
                        e.Handled = true;
                    }
                    break;
            }
        }
        #endregion

        #region Container Events

        /// <summary>
        /// Handles the Loaded event of the MdiContainer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.RoutedEventArgs"/> instance containing the event data.</param>
        private void MdiContainer_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                System.Windows.Window wnd = System.Windows.Window.GetWindow(this);
                if (wnd != null)
                {
                    wnd.Activated += MdiContainer_Activated;
                    wnd.Deactivated += MdiContainer_Deactivated;
                }

                _windowCanvas.Width = _windowCanvas.ActualWidth;
                _windowCanvas.Height = _windowCanvas.ActualHeight;

                _windowCanvas.VerticalAlignment = VerticalAlignment.Top;
                _windowCanvas.HorizontalAlignment = HorizontalAlignment.Left;

                InvalidateSize();
            }
            catch { }
        }

        /// <summary>
        /// Handles the Activated event of the MdiContainer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void MdiContainer_Activated(object sender, EventArgs e)
        {
            try
            {
                if (Children.Count == 0)
                    return;

                int index = 0, maxZindex = Panel.GetZIndex(Children[0]);
                for (int i = 0; i < Children.Count; i++)
                {
                    int zindex = Panel.GetZIndex(Children[i]);
                    if (zindex > maxZindex)
                    {
                        maxZindex = zindex;
                        index = i;
                    }
                }
                Children[index].Focused = true;
            }
            catch { }
        }

        /// <summary>
        /// Handles the Deactivated event of the MdiContainer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void MdiContainer_Deactivated(object sender, EventArgs e)
        {
            try
            {
                if (Children.Count == 0)
                    return;

                for (int i = 0; i < _windowCanvas.Children.Count; i++)
                    Children[i].Focused = false;
            }
            catch { }
        }

        /// <summary>
        /// Handles the SizeChanged event of the MdiContainer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Windows.SizeChangedEventArgs"/> instance containing the event data.</param>
        private void MdiContainer_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (Children.Count == 0)
                return;

            for (int i = 0; i < Children.Count; i++)
            {
                MdiChild mdiChild = Children[i];
                if (mdiChild.WindowState == System.Windows.WindowState.Maximized)
                {
                    mdiChild.Width = ActualWidth;
                    mdiChild.Height = ActualHeight;
                }
                if (mdiChild.WindowState == System.Windows.WindowState.Minimized)
                {
                    mdiChild.Position = new System.Windows.Point(mdiChild.Position.X, mdiChild.Position.Y + e.NewSize.Height - e.PreviousSize.Height);
                }
            }
        }

        #endregion

        #region ResetPosition
        public void ResetPosition()
        {
            _XwindowOffset = 0;
            _YwindowOffset = 0;
        }
        #endregion

        #region ObservableCollection Events Posicion Ventanas

        /// <summary>
        /// Handles the CollectionChanged event of the Children control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.Collections.Specialized.NotifyCollectionChangedEventArgs"/> instance containing the event data.</param>
        private void Children_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        MdiChild mdiChild = Children[e.NewStartingIndex],
                            topChild = GetTopChild();
                        if (mdiChild is MdiForm)
                        {
                            if (topChild != null && topChild.WindowState == System.Windows.WindowState.Maximized)
                                mdiChild.Loaded += (s, a) => mdiChild.WindowState = System.Windows.WindowState.Maximized;
                            _XwindowOffset += WindowOffset;
                            if (bcApplication._Cascade)
                                _YwindowOffset += WindowOffset;
                            if (_windowCanvas.Children.Count == 0)
                            {
                                _XwindowOffset = 0;
                                _YwindowOffset = 0;
                            }
                            mdiChild.Position = new System.Windows.Point(_XwindowOffset, _YwindowOffset);
                            _windowCanvas.Children.Add(mdiChild);
                            mdiChild.Loaded += (s, a) => Focus(mdiChild);
                        }
                        else
                        {
                            _windowCanvas.Children.Add(mdiChild);
                            mdiChild.Loaded += (s, a) => Focus(mdiChild);
                        }
                    }
                    break;
                case NotifyCollectionChangedAction.Remove:
                    {
                        _windowCanvas.Children.Remove((MdiChild)e.OldItems[0]);
                        Focus(GetTopChild());
                    }
                    break;
                case NotifyCollectionChangedAction.Reset:
                    _windowCanvas.Children.Clear();
                    break;
            }
            InvalidateSize();
        }
        #endregion

        #region internal
        internal static void Focus(MdiChild mdiChild)
        {
            if (mdiChild == null)
                return;

            mdiChild.Container._buttons.Child = mdiChild.Buttons;

            int maxZindex = 0;
            for (int i = 0; i < mdiChild.Container.Children.Count; i++)
            {
                int zindex = Panel.GetZIndex(mdiChild.Container.Children[i]);
                if (zindex > maxZindex)
                    maxZindex = zindex;
                if (mdiChild.Container.Children[i] != mdiChild)
                {
                    mdiChild.Container.Children[i].Focused = false;
                }
                else
                    mdiChild.Focused = true;
            }
            Panel.SetZIndex(mdiChild, maxZindex + 1);
        }

        internal void InvalidateSize()
        {
            System.Windows.Point largestPoint = new System.Windows.Point(0, 0);

            for (int i = 0; i < Children.Count; i++)
            {
                MdiChild mdiChild = Children[i];

                System.Windows.Point farPosition = new System.Windows.Point(mdiChild.Position.X + mdiChild.Width, mdiChild.Position.Y + mdiChild.Height);

                if (farPosition.X > largestPoint.X)
                    largestPoint.X = farPosition.X;

                if (farPosition.Y > largestPoint.Y)
                    largestPoint.Y = farPosition.Y;
            }

            if (_windowCanvas.Width != largestPoint.X)
                _windowCanvas.Width = largestPoint.X;

            if (_windowCanvas.Height != largestPoint.Y)
                _windowCanvas.Height = largestPoint.Y;
        }

        internal MdiChild GetTopChild()
        {
            if (_windowCanvas.Children.Count < 1)
                return null;

            int index = 0, maxZindex = Panel.GetZIndex(_windowCanvas.Children[0]);
            for (int i = 1, zindex; i < _windowCanvas.Children.Count; i++)
            {
                zindex = Panel.GetZIndex(_windowCanvas.Children[i]);
                if (zindex > maxZindex)
                {
                    maxZindex = zindex;
                    index = i;
                }
            }
            return (MdiChild)_windowCanvas.Children[index];
        }
        #endregion

        #region Dependency Property Events


        private static void MenuValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            MdiContainer mdiContainer = (MdiContainer)sender;
            UIElement menu = (UIElement)e.NewValue;

            mdiContainer._menu.Child = menu;
        }

        private static void MdiLayoutValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            MdiContainer mdiContainer = (MdiContainer)sender;
            MdiLayout value = (MdiLayout)e.NewValue;

            if (value == MdiLayout.ArrangeIcons ||
                mdiContainer.Children.Count < 1)
                return;

            // 1. WindowState.Maximized -> WindowState.Normal
            List<MdiChild> minimizedWindows = new List<MdiChild>(),
                normalWindows = new List<MdiChild>();
            foreach (MdiChild mdiChild in mdiContainer.Children)
                switch (mdiChild.WindowState)
                {
                    case System.Windows.WindowState.Minimized:
                        minimizedWindows.Add(mdiChild);
                        break;
                    case System.Windows.WindowState.Maximized:
                        mdiChild.WindowState = System.Windows.WindowState.Normal;
                        normalWindows.Add(mdiChild);
                        break;
                    default:
                        normalWindows.Add(mdiChild);
                        break;
                }

            minimizedWindows.Sort(new MdiChildComparer());
            normalWindows.Sort(new MdiChildComparer());

            // 2. Arrange minimized windows
            double containerHeight = mdiContainer.InnerHeight;
            for (int i = 0; i < minimizedWindows.Count; i++)
            {
                MdiChild mdiChild = minimizedWindows[i];
                int capacity = Convert.ToInt32(mdiContainer.ActualWidth) / MdiChild.MinimizedWidth,
                    row = i / capacity + 1,
                    col = i % capacity;
                containerHeight = mdiContainer.InnerHeight - MdiChild.MinimizedHeight * row;
                double newLeft = MdiChild.MinimizedWidth * col;
                mdiChild.Position = new System.Windows.Point(newLeft, containerHeight);
            }

            // 3. Resize & arrange normal windows
            switch (value)
            {
                case MdiLayout.Cascade:
                    {
                        double newWidth = mdiContainer.ActualWidth * 0.58, // should be non-linear formula here
                            newHeight = containerHeight * 0.67,
                            windowOffset = 0;
                        foreach (MdiChild mdiChild in normalWindows)
                        {
                            if (mdiChild.Resizable)
                            {
                                mdiChild.Width = newWidth;
                                mdiChild.Height = newHeight;
                            }
                            mdiChild.Position = new System.Windows.Point(windowOffset, windowOffset);

                            windowOffset += WindowOffset;
                            if (windowOffset + mdiChild.Width > mdiContainer.ActualWidth)
                                windowOffset = 0;
                            if (windowOffset + mdiChild.Height > containerHeight)
                                windowOffset = 0;
                        }
                    }
                    break;
                case MdiLayout.TileHorizontal:
                    {
                        int cols = (int)Math.Sqrt(normalWindows.Count),
                            rows = normalWindows.Count / cols;

                        List<int> col_count = new List<int>(); // windows per column
                        for (int i = 0; i < cols; i++)
                        {
                            if (normalWindows.Count % cols > cols - i - 1)
                                col_count.Add(rows + 1);
                            else
                                col_count.Add(rows);
                        }

                        double newWidth = mdiContainer.ActualWidth / cols,
                            newHeight = containerHeight / col_count[0],
                            offsetTop = 0,
                            offsetLeft = 0;

                        for (int i = 0, col_index = 0, prev_count = 0; i < normalWindows.Count; i++)
                        {
                            if (i >= prev_count + col_count[col_index])
                            {
                                prev_count += col_count[col_index++];
                                offsetLeft += newWidth;
                                offsetTop = 0;
                                newHeight = containerHeight / col_count[col_index];
                            }

                            MdiChild mdiChild = normalWindows[i];
                            if (mdiChild.Resizable)
                            {
                                mdiChild.Width = newWidth;
                                mdiChild.Height = newHeight;
                            }
                            mdiChild.Position = new System.Windows.Point(offsetLeft, offsetTop);
                            offsetTop += newHeight;
                        }
                    }
                    break;
                case MdiLayout.TileVertical:
                    {
                        int rows = (int)Math.Sqrt(normalWindows.Count),
                            cols = normalWindows.Count / rows;

                        List<int> col_count = new List<int>(); // windows per column
                        for (int i = 0; i < cols; i++)
                        {
                            if (normalWindows.Count % cols > cols - i - 1)
                                col_count.Add(rows + 1);
                            else
                                col_count.Add(rows);
                        }

                        double newWidth = mdiContainer.ActualWidth / cols,
                            newHeight = containerHeight / col_count[0],
                            offsetTop = 0,
                            offsetLeft = 0;

                        for (int i = 0, col_index = 0, prev_count = 0; i < normalWindows.Count; i++)
                        {
                            if (i >= prev_count + col_count[col_index])
                            {
                                prev_count += col_count[col_index++];
                                offsetLeft += newWidth;
                                offsetTop = 0;
                                newHeight = containerHeight / col_count[col_index];
                            }

                            MdiChild mdiChild = normalWindows[i];
                            if (mdiChild.Resizable)
                            {
                                mdiChild.Width = newWidth;
                                mdiChild.Height = newHeight;
                            }
                            mdiChild.Position = new System.Windows.Point(offsetLeft, offsetTop);
                            offsetTop += newHeight;
                        }
                    }
                    break;
            }
            mdiContainer.InvalidateSize();
            mdiContainer.MdiLayout = MdiLayout.ArrangeIcons;
        }

        #endregion

        #region Nested MdiChild comparerer

        internal class MdiChildComparer : IComparer<MdiChild>
        {
            #region IComparer<MdiChild> Members

            public int Compare(MdiChild x, MdiChild y)
            {
                return -1 * Canvas.GetZIndex(x).CompareTo(Canvas.GetZIndex(y));
            }

            #endregion
        }
        #endregion
    }
}