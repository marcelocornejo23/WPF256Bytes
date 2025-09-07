using Edl256;
using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace Wpf256
{
    public partial class ucContactsForm : UserControl
    {
        public Edl256.cmEntityContact oContacts;
        bool Active = false;
        public ucContactsForm()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            DataContext = oContacts;
            dtgEmails.ItemsSource = oContacts.Emails;
            dtgEmails.FormAction = Wpf256.Forms.Action.Insert;
            btnSave.IsEnabled = oContacts.EntityID == 0 ? false : true;
            ResizeGridHeight();
        }
        #endregion

        #region ResizeGridHeight
        double MinHeight = 80;
        double MaxHeight = 400;
        double RowHeight = 20;
        private void ResizeGridHeight()
        {
            double GridHeight = (oContacts.Emails.Count + 1) * RowHeight;
            if (GridHeight < MinHeight)
                GridHeight = MinHeight;
            else
            {
                if (GridHeight > MaxHeight)
                    GridHeight = MaxHeight;
            }
            dtgEmails.Height = GridHeight;
        }
        #endregion

        #region btnSave
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Brl256.brAppDocsEmails oBrl = new Brl256.brAppDocsEmails();
                int RetVal = oBrl.UpdData(oContacts, bcApplication._UserLog);
                Wpf256.CustomControls.TaskDialog.Show("SE ACTUALIZARON LOS CONTACTOS EN LA BASE DE DATOS");
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

        #region dtgEmails_MouseClick
        private void dtgEmails_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            dtgEmails_MouseClick(e, false);
        }

        private void dtgEmails_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgEmails_MouseClick(e, true);
        }

        private void dtgEmails_MouseClick(MouseButtonEventArgs e, bool Enabled)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                int IndexCol = columnHeader.DisplayIndex;
                if (IndexCol == 1)
                {
                    Active = !Active;
                    foreach (Edl256.dgEmailContact item in oContacts.Emails)
                    {
                        item.Active = Active;
                    }
                }
                else
                {
                    foreach (Edl256.dgEmailContact item in oContacts.Emails)
                    {
                        switch (IndexCol)
                        {
                            case 1:
                                item.Active = Enabled;
                                break;
                        }
                    }
                }

            }
        }
        #endregion

        #region CheckBox_Events
        private void CheckBox_Events(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
            }
        }
        #endregion
    }
}