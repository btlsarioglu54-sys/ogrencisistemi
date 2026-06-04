using NotHesaplama;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OgrenciiOtomasyon
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
        }

        private void btnOgrenciGit_Click(object sender, EventArgs e)
        {
            {
                OgrenciForm frm = new OgrenciForm();    
                frm.Show(); 
                this.Hide();
            }
        }
        private void btnCikis_Click(object sender, EventArgs e)
        {
            {
                Application.Exit();
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {
        }
        private void MenuForm_Load(object sender, EventArgs e)
        {
        }
        private void button2_Click(object sender, EventArgs e)
        {
        }
        private void btnNotİslemleri_Click(object sender, EventArgs e)
        {
            NotForm frm = new NotForm();
            frm.Show();
            this.Hide();
        }
        private void btnNotForm_Click(object sender, EventArgs e)
        {
            NotForm frm = new NotForm();
            frm.Show();
        }



    }


}
