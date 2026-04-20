using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Root_clarification
{
    public partial class RootClarification : Form
    {
        public RootClarification()
        {
            InitializeComponent();
        }

        private void Start_Click(object sender, EventArgs e)
        {
            this.Hide();
            BisectionMetod firstForm = new BisectionMetod();
            firstForm.FormClosed += (s, args) => Application.Exit();
            firstForm.Show();
        }
    }
}
