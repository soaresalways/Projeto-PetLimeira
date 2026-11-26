using PetLimeira.Data;
using PetLimeira.Models;
using PetLimeira.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PetLimeira.Forms
{
    public partial class MainForm : Form
    {
        private object dataGridView1;

        public MainForm()
        {
            InitializeComponent();


            Mensagem.Erro("Painel PetLimeira executado!");
        }


        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            DateTime dataHoraAgora = DateTime.Now;

            toolStripStatusLabel3.Text = dataHoraAgora.ToString();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Fechar a janela/instância
            Application.Exit();
        }

        private void youtubeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("explorer.exe", "https://www.youtube.com/@musicsmylife");
        }

        private void blocoDeNotasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("notepad.exe");
        }

        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("Calc.exe");
        }

        private void calendárioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("explorer.exe", "ms-calendar:");
        }

        private void ajudaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tutoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            {
                CadastroTutores formTutor = new CadastroTutores();
                formTutor.MdiParent = this;
                formTutor.WindowState = FormWindowState.Maximized;
                formTutor.Show();
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void animaisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AnimaisCadastroForm formAnimais = new AnimaisCadastroForm();
            
            formAnimais.MdiParent = this;
            formAnimais.WindowState = FormWindowState.Maximized;
            formAnimais.ControlBox = false;

            formAnimais.Show();
        }
    }
}

