using System.Reflection;
using System.Windows.Forms;

namespace Clinic
{
    public static class UIPerformanceHelper
    {
        public static void EnableDoubleBuffering(Control control)
        {
            if (control == null || control.IsDisposed)
                return;

            if (control is Form ||
                control is Panel ||
                control is DataGridView)
            {
                PropertyInfo property =
                    typeof(Control).GetProperty(
                        "DoubleBuffered",
                        BindingFlags.Instance |
                        BindingFlags.NonPublic);

                property?.SetValue(control, true, null);
            }

            foreach (Control child in control.Controls)
            {
                EnableDoubleBuffering(child);
            }
        }
    }
}