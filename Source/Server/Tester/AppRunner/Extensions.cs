namespace AppRunner
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;

    public static class Extensions
    {
        /// <summary>
        /// Invokes the specified <paramref name="action"/> on the thread that owns     
        /// the <paramref name="control"/>.</summary>
        /// <typeparam name="TControl">type of the control to work with</typeparam>
        /// <param name="control">The control to execute action against.</param>
        /// <param name="action">The action to on the thread of the control.</param>
        public static void Invoke<TControl>(this TControl control, Action action)
          where TControl : Control
        {
            if (!control.InvokeRequired)
            {
                action();
            }
            else
            {
                control.Invoke(action);
            }
        }

        public static void AppendText(this RichTextBox box, string text, Color color)
        {
            box.SelectionStart = box.TextLength;
            box.SelectionLength = 0;

            box.SelectionColor = color;
            box.AppendText(text);
            box.SelectionColor = box.ForeColor;
        }
    }
}
