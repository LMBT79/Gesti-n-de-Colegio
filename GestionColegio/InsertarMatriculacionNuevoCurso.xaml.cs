using System;
using System.Linq;
using System.Windows;
using GestionColegio.Modelo;

namespace GestionColegio
{
    public partial class InsertarMatriculacionNuevoCurso : Window
    {
        public InsertarMatriculacionNuevoCurso()
        {
            InitializeComponent();
            CargarEstudiantes(); // Cargar la lista de estudiantes al abrir la ventana
        }

        // Método para cargar la lista de estudiantes en el ComboBox
        private void CargarEstudiantes()
        {
            try
            {
                using (var db = new GestionColegioContext())
                {
                    cbEstudiantes.ItemsSource = db.Estudiantes
                        .Select(e => new { e.Id, NombreCompleto = e.Nombre + " " + e.Apellido })
                        .ToList();
                    cbEstudiantes.DisplayMemberPath = "NombreCompleto";
                    cbEstudiantes.SelectedValuePath = "Id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los estudiantes: " + ex.Message);
            }
        }

        // Método para matricular un estudiante en un nuevo curso
        private void BtnMatricular_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cbEstudiantes.SelectedValue == null || string.IsNullOrWhiteSpace(txtNombreCurso.Text))
                {
                    MessageBox.Show("Selecciona un estudiante e ingresa el nombre del nuevo curso.");
                    return;
                }

                int estudianteID = (int)cbEstudiantes.SelectedValue;
                string nombreCurso = txtNombreCurso.Text;
                string descripcion = txtDescripcion.Text;

                using (var db = new GestionColegioContext())
                {
                    // Crear el nuevo curso
                    var nuevoCurso = new Curso
                    {
                        NombreCurso = nombreCurso,
                        Descripcion = descripcion
                    };
                    db.Cursos.Add(nuevoCurso);
                    db.SaveChanges();

                    // Obtener el ID del curso recién insertado
                    int cursoID = nuevoCurso.Id;

                    // Crear la nueva matriculación
                    var nuevaMatriculacion = new Matriculacion
                    {
                        EstudianteId = estudianteID,
                        CursoId = cursoID,
                        FechaMatriculacion = DateTime.Now
                    };

                    db.Matriculaciones.Add(nuevaMatriculacion);
                    db.SaveChanges();

                    MessageBox.Show("Matriculación realizada correctamente.");

                    // Limpiar los campos
                    cbEstudiantes.SelectedIndex = -1;
                    txtNombreCurso.Clear();
                    txtDescripcion.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al matricular: " + ex.Message);
            }
        }
    }
}
