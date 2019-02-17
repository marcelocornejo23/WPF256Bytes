using System;

namespace Wpf256.CustomControls
{
    public delegate void TaskDialogEventHandler(object sender, TaskDialogEventArgs e);
    public class TaskDialogEventArgs : EventArgs
    {
        public TaskDialogWindow Window { get; internal set; }
    }
}
