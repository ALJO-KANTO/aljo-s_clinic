using System;
using System.Reflection;
using System.Windows.Forms;

namespace Clinic
{
    public static class UIPerformanceHelper
    {
        private static readonly PropertyInfo DoubleBufferProperty =
            typeof(Control).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance |
                BindingFlags.NonPublic);

        public static void EnableDoubleBuffering(Control control)
        {
            if (control == null || control.IsDisposed)
                return;

            if (control is Form ||
                control is Panel ||
                control is DataGridView ||
                control is UserControl ||
                control is GroupBox)
            {
                if (DoubleBufferProperty != null)
                {
                    DoubleBufferProperty.SetValue(
                        control, true, null);
                }
            }

            foreach (Control child in control.Controls)
            {
                EnableDoubleBuffering(child);
            }
        }

        public static DialogResult ShowOptimizedDialog(
            Form form,
            IWin32Window owner = null)
        {
            if (form == null)
                throw new ArgumentNullException(nameof(form));

            form.SuspendLayout();

            try
            {
                EnableDoubleBuffering(form);
            }
            finally
            {
                form.ResumeLayout(true);
            }

            return owner == null
                ? form.ShowDialog()
                : form.ShowDialog(owner);
        }

        public static void UpdateLayout(
            Control control,
            Action update)
        {
            if (control == null ||
                control.IsDisposed ||
                update == null)
                return;

            control.SuspendLayout();

            try
            {
                update();
            }
            finally
            {
                control.ResumeLayout(true);
            }
        }
    }
}