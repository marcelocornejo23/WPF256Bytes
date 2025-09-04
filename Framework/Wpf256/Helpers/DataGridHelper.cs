using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.ComponentModel;
using System.Reflection;
using System.Collections;

namespace Wpf256
{
    public static class DataGridHelper
    {
        #region Grid
        public static System.Windows.DependencyObject FindFirstControlInChildren(System.Windows.DependencyObject obj, string controlType)
        {
            if (obj == null)
                return null;

            // Get a list of all occurrences of a particular type of control (eg "CheckBox") 
            IEnumerable<System.Windows.DependencyObject> ctrls = FindInVisualTreeDown(obj, controlType);
            if (ctrls.Count() == 0)
                return null;

            return ctrls.First();
        }

        public static IEnumerable<System.Windows.DependencyObject> FindInVisualTreeDown(System.Windows.DependencyObject obj, string type)
        {
            if (obj != null)
            {
                if (obj.GetType().ToString().EndsWith(type))
                {
                    yield return obj;
                }

                for (var i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(obj); i++)
                {
                    foreach (var child in FindInVisualTreeDown(System.Windows.Media.VisualTreeHelper.GetChild(obj, i), type))
                    {
                        if (child != null)
                        {
                            yield return child;
                        }
                    }
                }
            }
            yield break;
        }
        #endregion

        #region Gets the visual child of an element
        /// <typeparam name="T">Expected type</typeparam>          
        /// <param name="parent">The parent of the expected element</param>          
        /// <returns>A visual child</returns>          
        public static T GetVisualChild<T>(Visual parent) where T : Visual
        {
            T child = default(T);
            int numVisuals = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < numVisuals; i++)
            {
                Visual v = (Visual)VisualTreeHelper.GetChild(parent, i);
                child = v as T;
                if (child == null)
                {
                    child = GetVisualChild<T>(v);
                }
                if (child != null)
                {
                    break;
                }
            }
            return child;
        }
        #endregion

        #region Gets the specified cell of the DataGrid 
        /// <param name="grid">The DataGrid instance</param>          
        /// <param name="row">The row of the cell</param>          
        /// <param name="column">The column index of the cell</param>          
        /// <returns>A cell of the DataGrid</returns>          
        public static DataGridCell GetCell(this DataGrid grid, DataGridRow row, int column)
        {
            try
            {
                if (row != null)
                {
                    DataGridCellsPresenter presenter = GetVisualChild<DataGridCellsPresenter>(row);
                    if (presenter == null)
                    {
                        grid.ScrollIntoView(row, grid.Columns[column]);
                        presenter = GetVisualChild<DataGridCellsPresenter>(row);
                    }
                    if (presenter != null)
                    {
                        DataGridCell cell = (DataGridCell)presenter.ItemContainerGenerator.ContainerFromIndex(column);
                        return cell;
                    }
                }
            }
            catch (Exception exCmd)
            {
                string Msg = exCmd.Message;
                return null;
            }
            return null;
        }
        #endregion

        #region Gets the specified cell of the DataGrid
        /// <param name="grid">The DataGrid instance</param>          
        /// <param name="row">The row index of the cell</param>          
        /// <param name="column">The column index of the cell</param>          
        /// <returns>A cell of the DataGrid</returns>          
        public static DataGridCell GetCell(this DataGrid grid, int row, int column)
        {
            DataGridRow rowContainer = grid.GetRow(row);
            return grid.GetCell(rowContainer, column);
        }
        #endregion

        #region Gets the specified row of the DataGrid
        /// <param name="grid">The DataGrid instance</param>          
        /// <param name="index">The index of the row</param>          
        /// <returns>A row of the DataGrid</returns>          
        public static DataGridRow GetRow(this DataGrid grid, int index)
        {
            DataGridRow row = (DataGridRow)grid.ItemContainerGenerator.ContainerFromIndex(index);
            if (row == null)
            {
                // May be virtualized, bring into view and try again.                  
                grid.UpdateLayout();
                if (grid.Items.Count > 0)
                {
                    grid.ScrollIntoView(grid.Items[index]);
                    row = (DataGridRow)grid.ItemContainerGenerator.ContainerFromIndex(index);
                }
            }
            return row;
        }
        #endregion

        #region Gets the selected row of the DataGrid
        /// <param name="grid">The DataGrid instance</param>          
        public static DataGridRow GetSelectedRow(this DataGrid grid)
        {
            return (DataGridRow)grid.ItemContainerGenerator.ContainerFromItem(grid.SelectedItem);
        }
        #endregion

        #region GetDataGridRows
        public static IEnumerable<DataGridRow> GetDataGridRows(DataGrid grid)
        {
            var itemsSource = grid.ItemsSource as IEnumerable;
            if (null != itemsSource)
            {
                foreach (var item in itemsSource)
                {
                    var row = grid.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
                    if (null != row) yield return row;
                }
            }
            //var itemsSource = grid.ItemsSource as IEnumerable;
            //if (null == itemsSource) yield return null;
            //foreach (var item in itemsSource)
            //{
            //    var row = grid.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
            //    if (null != row) yield return row;
            //}
        }
        #endregion

        #region GetGridColumHeader
        public static DataGridColumnHeader GetHeader(DataGridColumn column, DependencyObject reference)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(reference); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(reference, i);

                DataGridColumnHeader colHeader = child as DataGridColumnHeader;
                if ((colHeader != null) && (colHeader.Column == column))
                {
                    return colHeader;
                }

                colHeader = GetHeader(column, child);
                if (colHeader != null)
                {
                    return colHeader;
                }
            }

            return null;
        }
        #endregion

        #region Obtiene el Valor de un DataGridTextColumn
        /// <param name="grid">The DataGrid instance</param>          
        /// <param name="row">The row index of the cell</param>          
        /// <param name="column">The column index of the cell</param>          
        /// <returns>string value</returns>          
        public static string GetDataGridTextColumn(DataGrid grid, int row, int column)
        {
            string RetVal = "";
            try
            {
                FrameworkElement fe = grid.Columns[column].GetCellContent(grid.GetRow(row));
                if (fe != null)
                    RetVal = ((TextBlock)fe).Text.Trim();
            }
            catch (Exception)
            {
            }
            return RetVal;
        }
        #endregion

        #region GetRowIndex
        public static int GetRowIndex(DataGridRow row)
        {
            DataGrid dataGrid =
                ItemsControl.ItemsControlFromItemContainer(row)
                as DataGrid;

            int index = row == null ? -1 : dataGrid.ItemContainerGenerator.
                IndexFromContainer(row);

            return index;
        }
        public static int GetRowIndex(DataGridCell cel)
        {
            DependencyObject dep = cel;
            while ((dep != null) & !(dep is DataGridRow))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            DataGridRow row = dep as DataGridRow;
            DataGrid dataGrid =
                ItemsControl.ItemsControlFromItemContainer(row)
                as DataGrid;

            int index = dataGrid.ItemContainerGenerator.
                IndexFromContainer(row);

            return index;
        }
        #endregion

        #region GetColumnDisplayIndex
        public static int GetColumnDisplayIndex(DataGridCell cel)
        {
            DataGridBoundColumn col =
               cel.Column as DataGridBoundColumn;
            int index = col == null ? -1 : col.DisplayIndex;
            return index;
        }
        #endregion

        #region GetBoundValue
        public static object GetBoundValue(DataGridRow row, DataGridCell cell)
        {
            object value = "";
            if (row != null & cell != null)
            {
                DataGridBoundColumn col = cell.Column as DataGridBoundColumn;
                if (col != null)
                {
                    Binding binding = col.Binding as Binding;
                    string boundPropertyName = binding.Path.Path;
                    object data = row.Item;
                    if (data != null)
                    {
                        PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(data);
                        PropertyDescriptor property = properties[boundPropertyName];
                        if (property != null)
                            value = property.GetValue(data);
                    }
                }
            }
            return value;
        }
        #endregion

        #region SortDataGrid
        public static void SortDataGrid(DataGrid dataGrid, int columnIndex = 0, ListSortDirection sortDirection = ListSortDirection.Ascending)
        {
            try
            {
                var column = dataGrid.Columns[columnIndex];
                // Clear current sort descriptions
                dataGrid.Items.SortDescriptions.Clear();

                // Add the new sort description
                dataGrid.Items.SortDescriptions.Add(new SortDescription(column.SortMemberPath, sortDirection));
                // Apply sort
                foreach (var col in dataGrid.Columns)
                {
                    col.SortDirection = null;
                }
                column.SortDirection = sortDirection;
                // Refresh items to display sort
                dataGrid.Items.Refresh();
            }
            catch { }
        }
        #endregion

        #region GetSeletedCell
        /// <summary>
        /// Gets the currently selected (focused) cell.
        /// </summary>
        /// <param name="grid">The DataGrid.</param>
        /// <returns>DataGridCell or null if no cell is currently selected.</returns>
        public static DataGridCell GetSelectedCell(this DataGrid grid)
        {
            var row = grid.GetSelectedRow();
            if (row != null)
            {
                for (int i = 0; i < grid.Columns.Count; i++)
                {
                    var cell = grid.GetCell(row, i);
                    if (cell != null)
                    {
                        if (cell.IsFocused)
                            return cell;
                    }
                }
            }
            return null;
        }
        #endregion

        #region CheckUniqueRow
        public static bool IsUniqueRow(List<Edl256.dgRow> Collection)
        {
            if (Collection.Count > 1)
            {
                string UniqueID = Collection[Collection.Count - 1].UniqueID.ToString();
                for (int i = 0; i < Collection.Count - 1; i++)
                {
                    if (UniqueID == Collection[i].UniqueID)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        #endregion
    }
}

