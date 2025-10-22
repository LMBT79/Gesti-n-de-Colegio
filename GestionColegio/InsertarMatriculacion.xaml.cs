using System;
using System.Linq;
using System.Windows;
using GestionColegio.Modelo;

namespace GestionColegio
{
    public partial class InsertarMatriculacion : Window
    {
        public InsertarMatriculacion()
        {
            InitializeComponent();
            CargarDatos(); // Cargar los datos de estudiantes y cursos al abrir la ventana
        }

        // Método para cargar estudiantes y cursos en los ComboBox
        private void CargarDatos()
        {
            try
            {
                using (var db = new GestionColegioContext())
                {
                    // Cargar estudiantes en el ComboBox
                    cbEstudiantes.ItemsSource = db.Estudiantes
                        .Select(e => new { e.Id, NombreCompleto = e.Nombre + " " + e.Apellido })
                        .ToList();
                    cbEstudiantes.DisplayMemberPath = "NombreCompleto";
                    cbEstudiantes.SelectedValuePath = "Id";

                    // Cargar cursos en el ComboBox
                    cbCursos.ItemsSource = db.Cursos
                        .Select(c => new { c.Id, c.NombreCurso })
                        .ToList();
                    cbCursos.DisplayMemberPath = "NombreCurso";
                    cbCursos.SelectedValuePath = "Id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
        }

        // Método para matricular un estudiante en un curso seleccionado
        private void BtnMatricular_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cbEstudiantes.SelectedValue == null || cbCursos.SelectedValue == null)
                {
                    MessageBox.Show("Selecciona un estudiante y un curso.");
                    return;
                }

                int estudianteID = (int)cbEstudiantes.SelectedValue;
                int cursoID = (int)cbCursos.SelectedValue;

                using (var db = new GestionColegioContext())
                {
                    // Verificar si ya existe una matriculación para este estudiante y curso
                    var existeMatricula = db.Matriculaciones
                        .Any(m => m.EstudianteId == estudianteID && m.CursoId == cursoID);

                    if (existeMatricula)
                    {
                        MessageBox.Show("Este estudiante ya está matriculado en este curso.");
                        return;
                    }

                    // Crear una nueva matriculación
                    var nuevaMatriculacion = new Matriculacion
                    {
                        EstudianteId = estudianteID,
                        CursoId = cursoID,
                        FechaMatriculacion = DateTime.Now
                    };

                    // Insertar la nueva matriculación en la base de datos
                    db.Matriculaciones.Add(nuevaMatriculacion);
                    db.SaveChanges();

                    MessageBox.Show("Matriculación realizada correctamente.");

                    // Limpiar selección de los ComboBox
                    cbEstudiantes.SelectedIndex = -1;
                    cbCursos.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al matricular: " + ex.Message);
            }
        }
    }
}
