using System.Drawing;
using System.Windows.Forms;
using Translator.Core;

namespace Translator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            foreach (Language language in Language.All) { cmbKaynak.Items.Add(language); cmbHedef.Items.Add(language); }
            cmbKaynak.SelectedIndex = 1;
            cmbHedef.SelectedIndex = 0;
        }
    }
}
