using PetLimeira.Data;
using PetLimeira.Models;

namespace PetLimeira.Forms
{
    public partial class AnimaisCadastroForm : Form
    {
        private readonly BancoContext _context = new BancoContext();

        public AnimaisCadastroForm()
        {
            InitializeComponent();

            Load += AnimaisCadastroForm_Load;
            btnAdicionar.Click += btnAdd_Click;
            btnLimpar.Click += btnLimpar_Click;
        }

        private void AnimaisCadastroForm_Load(object? sender, EventArgs e)
        {
            CarregarTutores();
            ListarAnimais();


        }

        private void CarregarTutores()
        {
            cmbTutor.DisplayMember = "nome";
            cmbTutor.ValueMember = "IdTutor";
            cmbTutor.DataSource = _context.ControleTutor.OrderBy(t => t.nome).ToList();
            cmbTutor.SelectedIndex = -1;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(cmbEspecie.Text) ||
                cmbTutor.SelectedValue == null ||
                cmbSexo.SelectedIndex == -1)
            {
                MessageBox.Show("Preencha o tutor, o nome, a espécie e o sexo do animal.");
                return;
            }

            if (nudPeso.Value <= 0)
            {
                MessageBox.Show("Informe o peso do animal.");
                return;
            }

            var animal = new Pet
            {
                Nome = txtNome.Text.Trim(),
                Especie = cmbEspecie.Text.Trim(),
                Raca = txtRaca.Text.Trim(),
                Sexo = cmbSexo.SelectedIndex == 0 ? Sexo.M : Sexo.F,
                DataNascimento = dtpNascimento.Value.Date,
                Peso = nudPeso.Value,
                Castrado = chkCastrado.Checked,
                Id_Tutor = (int)cmbTutor.SelectedValue
            };

            _context.ControlePet.Add(animal);
            _context.SaveChanges();

            MessageBox.Show("Animal cadastrado com sucesso!");
            LimparCampos();
            ListarAnimais();
        }

        private void btnLimpar_Click(object? sender, EventArgs e)
        {
            LimparCampos();
        }

        private void ListarAnimais()
        {
            var lista = (from a in _context.ControlePet
                         join t in _context.ControleTutor on a.Id_Tutor equals t.IdTutor
                         orderby a.Nome
                         select new
                         {
                             ID = a.Id_Animal,
                             Nome = a.Nome,
                             Espécie = a.Especie,
                             Raça = a.Raca,
                             Sexo = a.Sexo,
                             Nascimento = a.DataNascimento,
                             Peso = a.Peso,
                             Castrado = a.Castrado ? "Sim" : "Não",
                             Tutor = t.nome
                         }).ToList();

            dgvAnimais.DataSource = lista;
        }

        private void LimparCampos()
        {
            cmbTutor.SelectedIndex = -1;
            txtNome.Clear();
            cmbEspecie.SelectedIndex = -1;
            txtRaca.Clear();
            cmbSexo.SelectedIndex = -1;
            dtpNascimento.Value = DateTime.Today;
            nudPeso.Value = 0;
            chkCastrado.Checked = false;
            txtNome.Focus();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)

              {
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(cmbEspecie.Text) ||
                cmbTutor.SelectedValue == null ||
                cmbSexo.SelectedIndex == -1)
            {
                MessageBox.Show("Preencha o tutor, o nome, a espécie e o sexo do animal.");
                return;
            }

            if (nudPeso.Value <= 0)
            {
                MessageBox.Show("Informe o peso do animal.");
                return;
            }

            var animal = new Pet
            {
                Nome = txtNome.Text.Trim(),
                Especie = cmbEspecie.Text.Trim(),
                Raca = txtRaca.Text.Trim(),
                Sexo = cmbSexo.SelectedIndex == 0 ? Sexo.M : Sexo.F,
                DataNascimento = dtpNascimento.Value.Date,
                Peso = nudPeso.Value,
                Castrado = chkCastrado.Checked,
                Id_Tutor = (int)cmbTutor.SelectedValue
            };

            _context.ControlePet.Add(animal);
            _context.SaveChanges();

            MessageBox.Show("Animal cadastrado com sucesso!");
            LimparCampos();
            ListarAnimais();
        }
    }
    }
