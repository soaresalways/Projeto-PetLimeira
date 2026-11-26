using Microsoft.EntityFrameworkCore;
using PetLimeira.Data;
using PetLimeira.Models;
using PetLimeira.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace PetLimeira.Forms
{
    public partial class CadastroTutores : Form
    {
        private int IdSelecionado = 0;

        public CadastroTutores()
        {
            InitializeComponent();
            ListarTutores();

            // Desabilitar os botões Excluir e Atualizar - mesma coisa feita na TabelaCopa.slnx
            btnAtualizar.Enabled = false;
            btnExcluir.Enabled = false;
        }

        // Método para listar os tutores
        private void ListarTutores(string filtro = "")
        {
            var banco = new BancoContext();

            var tutores = banco.ControleTutor.ToList();

            dataGridView1.DataSource = tutores;
        }

        private void CadastroTutores_Load(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        // Botão Adicionar
        private void button1_Click(object sender, EventArgs e)
        {
            // Verifica se o formulário é válido
            if (!CamposValidos())
            {
                return;
            }

            // Cria a conexão com o banco
            var banco = new BancoContext();

            // Cria o objeto Tutor
            var tutor = new Tutor
            {
                nome = txtNome.Text,
                cpf = txtCpf.Text,
                rua = txtRua.Text,
                numero = txtNum.Text,
                bairro = txtBairro.Text,
                cep = txtCep.Text,
                cidade = txtCidade.Text,
                telefone = txtTel.Text
            };

            // Adiciona o tutor no banco
            banco.ControleTutor.Add(tutor);

            // Salva no banco
            banco.SaveChanges();

            Mensagem.Aviso("Dados gravados com sucesso");

            // Atualiza o DataGridView
            ListarTutores();

            // Limpa os campos
            LimparCampos();
        }

        // Método para validar os campos
        private bool CamposValidos()
        {
            if (txtNome.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe o nome");
                txtNome.Focus();
                return false;
            }

            if (txtCpf.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe o CPF");
                txtCpf.Focus();
                return false;
            }

            if (txtRua.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe a Rua");
                txtRua.Focus();
                return false;
            }

            if (txtBairro.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe o Bairro");
                txtBairro.Focus();
                return false;
            }


            if (txtTel.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe o Telefone");
                txtTel.Focus();
                return false;
            }

            if (txtNum.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe o Número");
                txtNum.Focus();
                return false;
            }


            if (txtCep.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe o CEP");
                txtCep.Focus();
                return false;
            }

            if (txtCidade.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe a Cidade");
                txtCidade.Focus();
                return false;
            }


            return true;
        }

        // Método para limpar os campos
        private void LimparCampos()
        {
            txtNome.Clear();
            txtCpf.Clear();
            txtRua.Clear();
            txtNum.Clear();
            txtBairro.Clear();
            txtCep.Clear();
            txtCidade.Clear();
            txtTel.Clear();
            txtNome.Focus();
            btnCadastrar.Enabled = true;
            btnAtualizar.Enabled = false;
            btnExcluir.Enabled = false;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {

            // Desabilitar otão Add para evitar que o usuário clique em Cadastrar enquanto está editando um registro
            btnCadastrar.Enabled = false;

            // Habilitar os botões Atualizar e Excluir
            btnAtualizar.Enabled = true;
            btnExcluir.Enabled = true;

            if (e.RowIndex < 0)
            {
                return;
            }

            var objTutor = dataGridView1.Rows[e.RowIndex].DataBoundItem as Tutor;

            if (objTutor == null)
            {
                return;
            }

            IdSelecionado = objTutor.IdTutor;
            txtNome.Text = objTutor.nome;
            txtCpf.Text = objTutor.cpf;
            txtRua.Text = objTutor.rua;
            txtNum.Text = objTutor.numero;
            txtBairro.Text = objTutor.bairro;
            txtCep.Text = objTutor.cep;
            txtCidade.Text = objTutor.cidade;
            txtTel.Text = objTutor.telefone;
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();

            btnAtualizar.Enabled = false;
            btnExcluir.Enabled = false;
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            if (IdSelecionado == 0)
            {
                Mensagem.Aviso("Selecione uma seleção no DataGrid para atualizar");
                return;
            }
            if (!CamposValidos())
            {
                return; // Encerrar a execução do método
            }

            var banco = new BancoContext();
            var objSelecao = banco.ControleTutor.Find(IdSelecionado);
            if (objSelecao == null)
            {
                return;
            }

            objSelecao.nome = txtNome.Text;
            objSelecao.cpf = txtCpf.Text;
            objSelecao.rua = txtRua.Text;
            objSelecao.numero = txtNum.Text;
            objSelecao.bairro = txtBairro.Text;
            objSelecao.cep = txtCep.Text;
            objSelecao.cidade = txtCidade.Text;
            objSelecao.telefone = txtTel.Text;
            banco.SaveChanges();

            LimparCampos();
            ListarTutores();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ListarTutores(txtCampoBusca.Text);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            ListarTutores(txtCampoBusca.Text);
        }
    }
}
