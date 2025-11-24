using System.Drawing.Drawing2D;

namespace RegattaRaceOfficer.Controls
{
    /// <summary>
    /// Przycisk z zaokrąglonymi rogami
    /// </summary>
    public class RoundedButton : Button
    {
        private int borderRadius = 10;
        
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int BorderRadius
        {
            get => borderRadius;
            set
            {
                borderRadius = value;
                this.Invalidate();
            }
        }

        public RoundedButton()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.BackColor = AppColors.Navigation;
            this.ForeColor = AppColors.TextWhite;
            this.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            
            using (GraphicsPath path = GetRoundedRectangle(this.ClientRectangle, borderRadius))
            {
                this.Region = new Region(path);
                using (SolidBrush brush = new SolidBrush(this.BackColor))
                {
                    e.Graphics.FillPath(brush, path);
                }
            }

            TextRenderer.DrawText(e.Graphics, this.Text, this.Font, this.ClientRectangle, 
                this.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private GraphicsPath GetRoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();

            if (radius == 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            // Górny lewy róg
            path.AddArc(arc, 180, 90);

            // Górny prawy róg
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);

            // Dolny prawy róg
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            // Dolny lewy róg
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }
    }
}
