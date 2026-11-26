using PetLimeira.Data;
using PetLimeira.Models;
using PetLimeira.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PetLimeira.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            CriarHashParaOBanco(); // Chama o método para criar a hash da senha e salvar no banco de dados
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (txtLogin.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe o login");
                txtLogin.Focus();
                return;
            }

            if (txtSenha.Text.Trim() == "")
            {
                Mensagem.Aviso("Informe a senha");
                txtSenha.Focus();
                return;
            }

            var banco = new BancoContext();

            var usuario = banco.ControleUsuario
            .FirstOrDefault(userDoBanco =>
            userDoBanco.Login == txtLogin.Text.Trim());



            if (usuario == null ||
                    !HashSenha.Verificar(txtSenha.Text, usuario.Senha))
            {
                Mensagem.Aviso("Usuário ou senha inválidos");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }

        }

        private void CriarHashParaOBanco()
        {
            var minhaHash = HashSenha.GerarSenhaHash("123"); //Antes a senha era "12356", agora a senha é "123" e será gerada a hash para ser salva no banco de dados

            var banco = new BancoContext();
            var admin = new Usuario
            {
                Login = "dono",
                Senha = minhaHash
            };

            banco.ControleUsuario.Add(admin);
            banco.SaveChanges();
        }
        // Usuários que funcionam ate o momento (06/10/2026):
        // -> login: dono, senha: 123
        // -> login: admin, senha: 123456


    }
}
