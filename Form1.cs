using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SE_EVA_CRD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }

        private void evaluarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Views.FrmEvaluar frmEva = new Views.FrmEvaluar();
            frmEva.MdiParent = this;
            frmEva.Show();
        }

        private void registrarYEvaluarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Views.FrmCrearCliente frmCrear = new Views.FrmCrearCliente();
            frmCrear.MdiParent = this;
            frmCrear.Show();
        }
    }
}
