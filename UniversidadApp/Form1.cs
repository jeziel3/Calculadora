using Microsoft.Data.SqlClient;
using UniversidadApp.Modelos;
using UniversidadApp.Presentador;
using UniversidadApp.Repositorio;
using UniversidadApp.Vistas;


namespace UniversidadApp
{
    public partial class Form1 : Form, IEstudianteVista
    {
        public string Nombre => txtNombre.Text.Trim();
        public string Apellido => txtApellido.Text.Trim();
        public string Correo => txtCorreo.Text.Trim();

        private EstudiantePresentador _presenter;
        public Form1(IEstudianteRepositorio repositorio)
        {
            InitializeComponent();
            _presenter = new EstudiantePresentador(this, repositorio);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            _presenter.CargarEstudiantes();
        }

        public void MostrarEstudiante(List<Estudiante> estudiantes)
        {
            dgvEstudiante.DataSource = null;
            dgvEstudiante.DataSource = estudiantes;
        }

        public void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombre.Text))
            {
                MessageBox.Show("No puede estar vacio");
            }
            if (string.IsNullOrEmpty(txtApellido.Text))
            {
                MessageBox.Show("No puede estar vacio");
            }
            if (string.IsNullOrEmpty(txtCorreo.Text))
            {
                MessageBox.Show("No puede estar vacio");
            }


            _presenter.guardarEstudiante();



        }
    }

















}
