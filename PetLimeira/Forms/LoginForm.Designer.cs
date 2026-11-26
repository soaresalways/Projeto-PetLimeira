namespace PetLimeira.Forms
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtLogin = new TextBox();
            panel1 = new Panel();
            lbUsuario = new Label();
            lbSenha = new Label();
            panel2 = new Panel();
            txtSenha = new TextBox();
            btnEntrar = new Button();
            btnCancelar = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(94, 9);
            label1.Name = "label1";
            label1.Size = new Size(255, 21);
            label1.TabIndex = 0;
            label1.Text = "Bem-vindo ao Sistema de Login.";
            // 
            // txtLogin
            // 
            txtLogin.BorderStyle = BorderStyle.None;
            txtLogin.Location = new Point(3, 16);
            txtLogin.Multiline = true;
            txtLogin.Name = "txtLogin";
            txtLogin.PlaceholderText = "Usuários";
            txtLogin.Size = new Size(215, 34);
            txtLogin.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Window;
            panel1.Controls.Add(txtLogin);
            panel1.Location = new Point(12, 209);
            panel1.Name = "panel1";
            panel1.Size = new Size(440, 53);
            panel1.TabIndex = 2;
            // 
            // lbUsuario
            // 
            lbUsuario.AutoSize = true;
            lbUsuario.Location = new Point(15, 191);
            lbUsuario.Name = "lbUsuario";
            lbUsuario.Size = new Size(30, 15);
            lbUsuario.TabIndex = 3;
            lbUsuario.Text = "User";
            // 
            // lbSenha
            // 
            lbSenha.AutoSize = true;
            lbSenha.Location = new Point(15, 310);
            lbSenha.Name = "lbSenha";
            lbSenha.Size = new Size(57, 15);
            lbSenha.TabIndex = 5;
            lbSenha.Text = "Password";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Window;
            panel2.Controls.Add(txtSenha);
            panel2.Location = new Point(12, 328);
            panel2.Name = "panel2";
            panel2.Size = new Size(440, 53);
            panel2.TabIndex = 4;
            // 
            // txtSenha
            // 
            txtSenha.BorderStyle = BorderStyle.None;
            txtSenha.Location = new Point(3, 16);
            txtSenha.Multiline = true;
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '*';
            txtSenha.PlaceholderText = "Senha";
            txtSenha.Size = new Size(215, 34);
            txtSenha.TabIndex = 1;
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = Color.Blue;
            btnEntrar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrar.ForeColor = SystemColors.Window;
            btnEntrar.Location = new Point(24, 462);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(165, 71);
            btnEntrar.TabIndex = 6;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = false;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(258, 462);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(165, 71);
            btnCancelar.TabIndex = 7;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 601);
            Controls.Add(btnCancelar);
            Controls.Add(btnEntrar);
            Controls.Add(lbSenha);
            Controls.Add(panel2);
            Controls.Add(lbUsuario);
            Controls.Add(panel1);
            Controls.Add(label1);
            Name = "LoginForm";
            Text = "LoginForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtLogin;
        private Panel panel1;
        private Label lbUsuario;
        private Label lbSenha;
        private Panel panel2;
        private TextBox txtSenha;
        private Button btnEntrar;
        private Button btnCancelar;
    }
}