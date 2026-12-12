using System.Drawing;
using System.Windows.Forms;

namespace Translator
{
    public class Form1 : Form
    {
        public Form1()
        {
            Text = "MTK Translator";
            ClientSize = new Size(960, 730);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;
            Controls.Add(new Label { Text = "MTK - Translator", AutoSize = true, Location = new Point(24, 20), ForeColor = Color.MidnightBlue, Font = new Font("Segoe UI", 18, FontStyle.Bold) });
        }
    }
}
