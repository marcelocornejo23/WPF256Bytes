using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf256.CustomControls
{
    public partial class ucFileDialog : ucCtrlBase
    {
        public static DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(ucFileDialog),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
        public static DependencyProperty DescriptionProperty = DependencyProperty.Register("Description", typeof(string),
            typeof(ucFileDialog), new PropertyMetadata(null));
        public string Text { get { return GetValue(TextProperty) as string; } set { SetValue(TextProperty, value); } }
        public string Description { get { return GetValue(DescriptionProperty) as string; } set { SetValue(DescriptionProperty, value); } }
        public List<Edl256.enFileAttachment> FileAttachments = new List<Edl256.enFileAttachment>();

        public ucFileDialog()
        {
            InitializeComponent();
            txt.Drop += txt_Drop;
            txt.PreviewDragOver += txt_PreviewDragOver;
        }

        #region BrowseFolder
        private void BrowseFolder(object sender, RoutedEventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                //dlg.Description = Description;
                //dlg.SelectedPath = Text;
                //dlg.ShowNewFolderButton = true;
                //dlg.Multiselect = true;
                DialogResult result = dlg.ShowDialog();
                if (result == System.Windows.Forms.DialogResult.OK)
                {
                    //foreach (String file in dlg.FileNames)
                    //{
                    //    System.Windows.MessageBox.Show(file);
                    //}


                    Text = dlg.FileName;
                    BindingExpression be = GetBindingExpression(TextProperty);
                    if (be != null)
                        be.UpdateSource();
                }
            }
        }
        #endregion

        #region Drag and Drop
        private void txt_PreviewDragOver(object sender, System.Windows.DragEventArgs e)
        {
            e.Handled = true;
        }

        private void txt_Drop(object sender, System.Windows.DragEventArgs e)
        {
            FileAttachments.Clear();
            if (e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(System.Windows.DataFormats.FileDrop);
                Text = files[0];
                for (int i = 0; i < files.Length; i++)
                {
                    FileAttachments.Add(new Edl256.enFileAttachment()
                    {
                        File = files[i]
                    });
                }
            }
            else
            {
                if (e.Data.GetDataPresent("FileGroupDescriptorW")) // Outlook
                {
                    var oOutLookObj = new Wpf256.Helpers.OutlookDataObject(e.Data);
                    string[] files = (string[])oOutLookObj.GetData("FileGroupDescriptorW");
                    Text = files[0];
                    MemoryStream[] ms = (MemoryStream[])oOutLookObj.GetData("FileContents");
                    for (int i = 0; i < files.Length; i++)
                    {
                        FileAttachments.Add(new Edl256.enFileAttachment()
                        {
                            File = files[i],
                            dataBinary=ms[i].ToArray()
                        });
                    }
                }
            }
        }
        #endregion
    }
}
