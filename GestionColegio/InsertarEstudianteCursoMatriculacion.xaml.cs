using System;
using System.Windows;
using GestionColegio.Modelo;

namespace GestionColegio
{
    public partial class InsertarEstudianteCursoMatriculacion : Window
    {
        public InsertarEstudianteCursoMatriculacion()
        {
            InitializeComponent();
        }

        // Método que se ejecuta cuando se presiona el botón Insertar y Matricular
        private void BtnInsertarMatricular_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var db = new GestionColegioContext())
                {
                    // Validación de los datos del estudiante
                    string nombreEstudiante = txtNombreEstudiante.Text;
                    string apellidoEstudiante = txtApellidoEstudiante.Text;
                    if (!int.TryParse(txtEdadEstudiante.Text, out int edadEstudiante))
                    {
                        MessageBox.Show("Por favor, ingresa una edad válida.");
                        return;
                    }

                    // Validación de los datos del curso
                    string nombreCurso = txtNombreCurso.Text;
                    string descripcionCurso = txtDescripcionCurso.Text;

                    if (string.IsNullOrWhiteSpace(nombreEstudiante) || string.IsNullOrWhiteSpace(apellidoEstudiante) ||
                        string.IsNullOrWhiteSpace(nombreCurso))
                    {
                        MessageBox.Show("Nombre del estudiante, apellido y nombre del curso son obligatorios.");
                        return;
                    }

                    // Insertar el estudiante
                    var nuevoEstudiante = new Estudiante
                    {
                        Nombre = nombreEstudiante,
                        Apellido = apellidoEstudiante,
                        Edad = edadEstudiante
                    };
                    db.Estudiantes.Add(nuevoEstudiante);
                    db.SaveChanges();

                    // Insertar el curso
                    var nuevoCurso = new Curso
                    {
                        NombreCurso = nombreCurso,
                        Descripcion = descripcionCurso
                    };
                    db.Cursos.Add(nuevoCurso);
                    db.SaveChanges();

                    // Matricular al estudiante en el curso
                    var nuevaMatriculacion = new Matriculacion
                    {
                        EstudianteId = nuevoEstudiante.Id,
                        CursoId = nuevoCurso.Id,
                        FechaMatriculacion = DateTime.Now
                    };
                    db.Matriculaciones.Add(nuevaMatriculacion);
                    db.SaveChanges();

                    MessageBox.Show("Estudiante, curso y matriculación creados con éxito.");

                    // Limpiar los campos
                    txtNombreEstudiante.Clear();
                    txtApellidoEstudiante.Clear();
                    txtEdadEstudiante.Clear();
                    txtNombreCurso.Clear();
                    txtDescripcionCurso.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar y matricular: " + ex.Message);
            }
        }
    }
}
