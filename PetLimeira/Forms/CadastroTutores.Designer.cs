namespace PetLimeira.Forms
{
    partial class CadastroTutores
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
            btnCadastrar = new Button();
            btnAtualizar = new Button();
            btnExcluir = new Button();
            btnLimpar = new Button();
            dataGridView1 = new DataGridView();
            txtNome = new TextBox();
            txtCpf = new TextBox();
            txtTel = new TextBox();
            txtRua = new TextBox();
            txtTel2 = new TextBox();
            txtCidade = new TextBox();
            txtCep = new TextBox();
            txtNum = new TextBox();
            groupBox1 = new GroupBox();
            txtBairro = new TextBox();
            txtCampoBusca = new TextBox();
            btnBuscar = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnCadastrar
            // 
            btnCadastrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastrar.Location = new Point(6, 359);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(75, 23);
            btnCadastrar.TabIndex = 0;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += button1_Click;
            // 
            // btnAtualizar
            // 
            btnAtualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAtualizar.Location = new Point(87, 359);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(75, 23);
            btnAtualizar.TabIndex = 1;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = true;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExcluir.Location = new Point(168, 359);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(75, 23);
            btnExcluir.TabIndex = 2;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.Location = new Point(249, 359);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(75, 23);
            btnLimpar.TabIndex = 3;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(362, 49);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(554, 467);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellClick += dataGridView1_CellClick_1;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(6, 38);
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Nome Completo";
            txtNome.Size = new Size(254, 23);
            txtNome.TabIndex = 5;
            // 
            // txtCpf
            // 
            txtCpf.Location = new Point(6, 79);
            txtCpf.Name = "txtCpf";
            txtCpf.PlaceholderText = "CPF";
            txtCpf.Size = new Size(209, 23);
            txtCpf.TabIndex = 6;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(6, 195);
            txtTel.Name = "txtTel";
            txtTel.PlaceholderText = "Telefone 1";
            txtTel.Size = new Size(168, 23);
            txtTel.TabIndex = 7;
            txtTel.TextChanged += textBox3_TextChanged;
            // 
            // txtRua
            // 
            txtRua.Location = new Point(6, 126);
            txtRua.Name = "txtRua";
            txtRua.PlaceholderText = "Rua";
            txtRua.Size = new Size(209, 23);
            txtRua.TabIndex = 8;
            txtRua.TextChanged += textBox4_TextChanged;
            // 
            // txtTel2
            // 
            txtTel2.Location = new Point(6, 224);
            txtTel2.Name = "txtTel2";
            txtTel2.PlaceholderText = "Telefone 2 (opcional)";
            txtTel2.Size = new Size(168, 23);
            txtTel2.TabIndex = 9;
            // 
            // txtCidade
            // 
            txtCidade.Location = new Point(125, 278);
            txtCidade.Name = "txtCidade";
            txtCidade.PlaceholderText = "Cidade";
            txtCidade.Size = new Size(90, 23);
            txtCidade.TabIndex = 10;
            // 
            // txtCep
            // 
            txtCep.Location = new Point(50, 278);
            txtCep.Name = "txtCep";
            txtCep.PlaceholderText = "CEP";
            txtCep.Size = new Size(69, 23);
            txtCep.TabIndex = 11;
            // 
            // txtNum
            // 
            txtNum.Location = new Point(6, 278);
            txtNum.Name = "txtNum";
            txtNum.PlaceholderText = "N°";
            txtNum.Size = new Size(38, 23);
            txtNum.TabIndex = 12;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtBairro);
            groupBox1.Controls.Add(txtNome);
            groupBox1.Controls.Add(txtCidade);
            groupBox1.Controls.Add(btnLimpar);
            groupBox1.Controls.Add(txtCep);
            groupBox1.Controls.Add(btnExcluir);
            groupBox1.Controls.Add(txtNum);
            groupBox1.Controls.Add(btnAtualizar);
            groupBox1.Controls.Add(txtCpf);
            groupBox1.Controls.Add(btnCadastrar);
            groupBox1.Controls.Add(txtRua);
            groupBox1.Controls.Add(txtTel);
            groupBox1.Controls.Add(txtTel2);
            groupBox1.Location = new Point(12, 11);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(344, 505);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "Dados do Tutor";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // txtBairro
            // 
            txtBairro.Location = new Point(6, 155);
            txtBairro.Name = "txtBairro";
            txtBairro.PlaceholderText = "Bairro";
            txtBairro.Size = new Size(209, 23);
            txtBairro.TabIndex = 13;
            // 
            // txtCampoBusca
            // 
            txtCampoBusca.Location = new Point(362, 20);
            txtCampoBusca.Name = "txtCampoBusca";
            txtCampoBusca.PlaceholderText = "Buscar Tutor";
            txtCampoBusca.Size = new Size(300, 23);
            txtCampoBusca.TabIndex = 14;
            txtCampoBusca.TextChanged += textBox1_TextChanged;
            // 
            // btnBuscar
            // 
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.Location = new Point(668, 19);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 15;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // CadastroTutores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(941, 528);
            Controls.Add(btnBuscar);
            Controls.Add(txtCampoBusca);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView1);
            Name = "CadastroTutores";
            Text = "CadastroTutores";
            Load += CadastroTutores_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private Button btnCadastrar;
        private Button btnAtualizar;
        private Button btnExcluir;
        private Button btnLimpar;
        private DataGridView dataGridView1;
        private TextBox txtNome;
        private TextBox txtCpf;
        private TextBox txtRua;
        private TextBox txtNum;
        private TextBox txtBairro;
        private TextBox txtCep;
        private TextBox txtCidade;
        private TextBox txtTel;
        private TextBox txtTel2;
        private GroupBox groupBox1;
        private TextBox txtCampoBusca;
        private Button btnBuscar;
    }
}