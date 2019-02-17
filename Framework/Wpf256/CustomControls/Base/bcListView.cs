using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;
using System.Windows;
using System.ComponentModel;
using System.Windows.Data;

namespace Wpf256.CustomControls
{
    public class bcListView : ListView
    {
        public double OriginalWidth = 0;
        public double OriginalFont = 0;

        private GridViewColumnHeader _lastHeaderClicked = null;
        private ListSortDirection _lastDirection = ListSortDirection.Ascending;

        public bcListView()
        {
            this.AddHandler(GridViewColumnHeader.ClickEvent,
                new RoutedEventHandler(GridViewColumnHeaderClickedHandler));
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
                CustomControls.TaskDialog.ShowException("RESIZE ERROR BCLISTVIEW", oEx);
            }
        }
        #endregion

        #region Sort
        private void Sort(string sortBy, ListSortDirection direction)
        {
            ICollectionView dataView = CollectionViewSource.GetDefaultView(this.ItemsSource);

            if (dataView != null)
            {
                dataView.SortDescriptions.Clear();
                SortDescription sd = new SortDescription(sortBy, direction);
                dataView.SortDescriptions.Add(sd);
                dataView.Refresh();
            }
        }

        private void GridViewColumnHeaderClickedHandler(object sender, RoutedEventArgs e)
        {
            GridViewColumnHeader headerClicked = e.OriginalSource as GridViewColumnHeader;
            ListSortDirection direction;

            if (headerClicked != null &&
                headerClicked.Role != GridViewColumnHeaderRole.Padding)
            {
                if (headerClicked != _lastHeaderClicked)
                {
                    direction = ListSortDirection.Ascending;
                }
                else
                {
                    if (_lastDirection == ListSortDirection.Ascending)
                    {
                        direction = ListSortDirection.Descending;
                    }
                    else
                    {
                        direction = ListSortDirection.Ascending;
                    }
                }

                // see if we have an attached SortPropertyName value
                string sortBy = GetSortPropertyName(headerClicked.Column);
                if (string.IsNullOrEmpty(sortBy))
                {
                    // otherwise use the column header name
                    sortBy = headerClicked.Column.Header as string;
                    // tengo que usar tag porque no me funciona 
                    // la linea anterior, tambien aunque obtuviera
                    // el nombre de la cabecera y esta no es el 
                    // nombre exacto del campo por el que quiero
                    // ordenar tampoco me sirve
                    // entonces en tag pongo el nombre del campo
                    // por el que quiero ordernar la columna
                    // si pudiera leer el campo que asigne en 
                    // databinding no tendria que repetir este
                    // dato en la propiedad tag
                    sortBy = headerClicked.Tag.ToString();
                }
                Sort(sortBy, direction);

                _lastHeaderClicked = headerClicked;
                _lastDirection = direction;
            }
        }

        public static readonly DependencyProperty SortPropertyNameProperty =
            DependencyProperty.RegisterAttached("SortPropertyName", typeof(string), typeof(bcListView));

        public static string GetSortPropertyName(GridViewColumn obj)
        {
            return (string)obj.GetValue(SortPropertyNameProperty);
        }

        public static void SetSortPropertyName(GridViewColumn obj, string value)
        {
            obj.SetValue(SortPropertyNameProperty, value);
        }
        #endregion
    }
}
