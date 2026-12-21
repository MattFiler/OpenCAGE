using System;
using System.Drawing;
using System.Windows.Forms;

namespace OpenCAGE.Theming
{
    // A rounded designer container for one native control. Keep its bindings, validation and accessibility intact.
    public class OCInputFrame : Panel
    {
        public OCInputFrame()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        private Color Fill => SystemInformation.HighContrast ? SystemColors.Window : OCStyle.InputFill;

        internal void RefreshStyle()
        {
            if (Controls.Count == 0) return;
            Control input = Controls[0];
            if (input is TextBoxBase text) text.BorderStyle = BorderStyle.None;
            if (input is UpDownBase number) number.BorderStyle = BorderStyle.None;
            if (input is ListBox list) list.BorderStyle = BorderStyle.None;
            if (input is ListView rows) rows.BorderStyle = BorderStyle.None;
            if (input is TreeView tree) tree.BorderStyle = BorderStyle.None;
            if (input is DataGridView grid)
            {
                grid.BorderStyle = BorderStyle.None;
                grid.BackgroundColor = Fill;
            }
            input.BackColor = Fill;
            if (input is ProgressBar)
                input.ForeColor = OCStyle.Fill;
            else
                input.ForeColor = SystemInformation.HighContrast ? SystemColors.WindowText :
                    input is TextBoxBase box && box.ReadOnly ? OCStyle.Muted : OCStyle.Text;
            PerformLayout();
            Invalidate();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible) RefreshStyle();
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (Controls.Count == 0) return;
            Control input = Controls[0];
            if (input.Dock == DockStyle.Fill) return;
            if (input is OCComboBox)
            {
                int y = Math.Max(2, (Height - input.Height) / 2);
                input.SetBounds(3, y, Math.Max(1, Width - 6), input.Height);
                return;
            }
            int inset = Math.Max(4, Font.Height / 2);
            bool multiline = input is TextBoxBase box && box.Multiline;
            if (multiline)
            {
                int hMulti = Math.Max(1, Height - 2 * inset);
                input.SetBounds(inset + 2, (Height - hMulti) / 2, Math.Max(1, Width - 2 * inset - 4), hMulti);
            }
            else
            {
                int h = Math.Min(input.Height, Math.Max(1, Height - 4));
                int hInset = Math.Min(inset, Math.Max(2, (Width - 16) / 4));
                input.SetBounds(hInset + 2, (Height - h) / 2, Math.Max(1, Width - 2 * hInset - 4), h);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (Controls.Count == 0) return;
            Control input = Controls[0];
            if (input.Focus() && e.Button == MouseButtons.Left && input is OCComboBox combo)
                combo.DroppedDown = true;
        }

        protected override void OnEnter(EventArgs e) { base.OnEnter(e); Invalidate(); }
        protected override void OnLeave(EventArgs e) { base.OnLeave(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.Clear(Parent?.BackColor ?? OCStyle.Canvas);
            Color line = ContainsFocus ? OCStyle.Accent : OCStyle.Border;
            if (SystemInformation.HighContrast) line = ContainsFocus ? SystemColors.Highlight : SystemColors.WindowText;
            OCStyle.Box(e.Graphics, new Rectangle(1, 1, Width - 3, Height - 3), Math.Max(3, Font.Height / 3), Fill, line);
        }
    }
}
