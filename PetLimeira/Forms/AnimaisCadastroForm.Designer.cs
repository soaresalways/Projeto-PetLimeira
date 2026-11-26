namespace PetLimeira.Forms
{
    partial class AnimaisCadastroForm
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
            dgvAnimais = new DataGridView();
            groupBox1 = new GroupBox();
            chkCastrado = new CheckBox();
            cmbSexo = new ComboBox();
            cmbEspecie = new ComboBox();
            dtpNascimento = new DateTimePicker();
            txtRaca = new TextBox();
            txtNome = new TextBox();
            nudPeso = new NumericUpDown();
            label8 = new Label();
            label7 = new Label();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            cmbTutor = new ComboBox();
            btnLimpar = new Button();
            btnExcluir = new Button();
            btnAtualizar = new Button();
            btnAdicionar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAnimais).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPeso).BeginInit();
            SuspendLayout();
            // 
            // dgvAnimais
            // 
            dgvAnimais.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAnimais.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAnimais.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAnimais.Location = new Point(421, 0);
            dgvAnimais.Name = "dgvAnimais";
            dgvAnimais.Size = new Size(379, 531);
            dgvAnimais.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkCastrado);
            groupBox1.Controls.Add(cmbSexo);
            groupBox1.Controls.Add(cmbEspecie);
            groupBox1.Controls.Add(dtpNascimento);
            groupBox1.Controls.Add(txtRaca);
            groupBox1.Controls.Add(txtNome);
            groupBox1.Controls.Add(nudPeso);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cmbTutor);
            groupBox1.Controls.Add(btnLimpar);
            groupBox1.Controls.Add(btnExcluir);
            groupBox1.Controls.Add(btnAtualizar);
            groupBox1.Controls.Add(btnAdicionar);
            groupBox1.Location = new Point(0, 24);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(421, 507);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Cadastro de Animais";
            // 
            // chkCastrado
            // 
            chkCastrado.AutoSize = true;
            chkCastrado.Location = new Point(8, 300);
            chkCastrado.Name = "chkCastrado";
            chkCastrado.Size = new Size(73, 19);
            chkCastrado.TabIndex = 32;
            chkCastrado.Text = "Castrado";
            chkCastrado.UseVisualStyleBackColor = true;
            // 
            // cmbSexo
            // 
            cmbSexo.FormattingEnabled = true;
            cmbSexo.Items.AddRange(new object[] { "Macho", "Fêmea" });
            cmbSexo.Location = new Point(104, 213);
            cmbSexo.Name = "cmbSexo";
            cmbSexo.Size = new Size(209, 23);
            cmbSexo.TabIndex = 31;
            // 
            // cmbEspecie
            // 
            cmbEspecie.FormattingEnabled = true;
            cmbEspecie.Items.AddRange(new object[] { "Cachorro", "Gato", "Pássaro", "Coelho", "Outro" });
            cmbEspecie.Location = new Point(61, 155);
            cmbEspecie.Name = "cmbEspecie";
            cmbEspecie.Size = new Size(252, 23);
            cmbEspecie.TabIndex = 30;
            // 
            // dtpNascimento
            // 
            dtpNascimento.Location = new Point(129, 242);
            dtpNascimento.Name = "dtpNascimento";
            dtpNascimento.Size = new Size(245, 23);
            dtpNascimento.TabIndex = 29;
            // 
            // txtRaca
            // 
            txtRaca.Location = new Point(61, 184);
            txtRaca.Name = "txtRaca";
            txtRaca.Size = new Size(252, 23);
            txtRaca.TabIndex = 28;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(111, 126);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(202, 23);
            txtNome.TabIndex = 27;
            // 
            // nudPeso
            // 
            nudPeso.Location = new Point(71, 271);
            nudPeso.Name = "nudPeso";
            nudPeso.Size = new Size(242, 23);
            nudPeso.TabIndex = 26;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 274);
            label8.Name = "label8";
            label8.Size = new Size(59, 15);
            label8.TabIndex = 25;
            label8.Text = "Peso (kg):";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 245);
            label7.Name = "label7";
            label7.Size = new Size(117, 15);
            label7.TabIndex = 24;
            label7.Text = "Data de Nascimento:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 216);
            label4.Name = "label4";
            label4.Size = new Size(92, 15);
            label4.TabIndex = 23;
            label4.Text = "Sexo do Animal:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 187);
            label2.Name = "label2";
            label2.Size = new Size(35, 15);
            label2.TabIndex = 22;
            label2.Text = "Raça:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 155);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 21;
            label1.Text = "Espécie:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 129);
            label6.Name = "label6";
            label6.Size = new Size(104, 15);
            label6.TabIndex = 14;
            label6.Text = "Nome do Animal: ";
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(143, 19);
            label5.Name = "label5";
            label5.Size = new Size(121, 28);
            label5.TabIndex = 13;
            label5.Text = "ÁREA DE PETS";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 103);
            label3.Name = "label3";
            label3.Size = new Size(75, 15);
            label3.TabIndex = 11;
            label3.Text = "Nome Tutor:";
            // 
            // cmbTutor
            // 
            cmbTutor.FormattingEnabled = true;
            cmbTutor.Location = new Point(111, 95);
            cmbTutor.Name = "cmbTutor";
            cmbTutor.Size = new Size(202, 23);
            cmbTutor.TabIndex = 4;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(273, 455);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(75, 23);
            btnLimpar.TabIndex = 3;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(192, 455);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(75, 23);
            btnExcluir.TabIndex = 2;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = true;
            // 
            // btnAtualizar
            // 
            btnAtualizar.Location = new Point(111, 455);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(75, 23);
            btnAtualizar.TabIndex = 1;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = true;
            // 
            // btnAdicionar
            // 
            btnAdicionar.Location = new Point(30, 455);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(75, 23);
            btnAdicionar.TabIndex = 0;
            btnAdicionar.Text = "Add";
            btnAdicionar.UseVisualStyleBackColor = true;
            btnAdicionar.Click += btnAdicionar_Click;
            // 
            // AnimaisCadastroForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 531);
            Controls.Add(groupBox1);
            Controls.Add(dgvAnimais);
            Name = "AnimaisCadastroForm";
            Text = "AnimaisCadastroForm";
            ((System.ComponentModel.ISupportInitialize)dgvAnimais).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPeso).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvAnimais;
        private GroupBox groupBox1;
        private Button btnLimpar;
        private Button btnExcluir;
        private Button btnAtualizar;
        private Button btnAdicionar;
        private Label label3;
        private ComboBox cmbTutor;
        private Label label5;
        private Label label8;
        private Label label7;
        private Label label4;
        private Label label2;
        private Label label1;
        private ComboBox comboBox5;
        private ComboBox comboBox4;
        private ComboBox comboBox2;
        private Label label6;
        private TextBox txtRaca;
        private TextBox txtNome;
        private NumericUpDown nudPeso;
        private DateTimePicker dtpNascimento;
        private ComboBox cmbSexo;
        private ComboBox cmbEspecie;
        private CheckBox chkCastrado;
    }
}