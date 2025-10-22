using System;
using System.Linq;
using System.Windows;
using GestionColegio.Modelo;

namespace GestionColegio
{
    public partial class ActualizarEstudiante : Window
    {
        public ActualizarEstudiante()
        {
            InitializeComponent();
            CargarEstudiantes(); // Carga la lista de estudiantes en el ComboBox al iniciar la ventana
        }

        // Método para cargar la lista de estudiantes en el ComboBox
        private void CargarEstudiantes()
        {
            try
            {
                using (var db = new GestionColegioContext())
                {
                    var estudiantes = db.Estudiantes
                        .Select(e => new { e.Id, NombreCompleto = e.Nombre + " " + e.Apellido })
                        .ToList();

                    cmbEstudiantes.ItemsSource = estudiantes;
                    cmbEstudiantes.DisplayMemberPath = "NombreCompleto";
                    cmbEstudiantes.SelectedValuePath = "Id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los estudiantes: " + ex.Message);
            }
        }

        // Método que se ejecuta cuando se selecciona un estudiante en el ComboBox
        private void CmbEstudiantes_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbEstudiantes.SelectedValue == null) return;

            int estudianteId = (int)cmbEstudiantes.SelectedValue;

            try
            {
                using (var db = new GestionColegioContext())
                {
                    // Busca el estudiante seleccionado en la base de datos
                    var estudiante = db.Estudiantes.Find(estudianteId);

                    if (estudiante != null)
                    {
                        // Muestra los datos del estudiante en los TextBox
                        txtNombre.Text = estudiante.Nombre;
                        txtApellido.Text = estudiante.Apellido;
                        txtEdad.Text = estudiante.Edad.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener los datos del estudiante: " + ex.Message);
            }
        }

        // Método para actualizar los datos de un estudiante
        private void BtnActualizar_Click(object sender, RoutedEventArgs e)
        {
            if (cmbEstudiantes.SelectedValue == null)
            {
                MessageBox.Show("Por favor, selecciona un estudiante.");
                return;
            }

            int estudianteId = (int)cmbEstudiantes.SelectedValue;

            try
            {
                using (var db = new GestionColegioContext())
                {
                    var estudiante = db.Estudiantes.Find(estudianteId);

                    if (estudiante != null)
                    {
                        // Actualiza los datos del estudiante con la información ingresada por el usuario
                        estudiante.Nombre = txtNombre.Text;
                        estudiante.Apellido = txtApellido.Text;
                        estudiante.Edad = int.Parse(txtEdad.Text);

                        db.SaveChanges(); // Guarda los cambios en la base de datos
                        MessageBox.Show("Estudiante actualizado correctamente.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar el estudiante: " + ex.Message);
            }
        }

        // Método para cerrar la ventana
        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
