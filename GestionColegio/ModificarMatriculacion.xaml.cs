using System;
using System.Linq;
using System.Windows;
using GestionColegio.Modelo;

namespace GestionColegio
{
    public partial class ModificarMatriculacion : Window
    {
        public ModificarMatriculacion()
        {
            InitializeComponent();
            CargarMatriculaciones(); // Cargar la lista de matriculaciones al abrir la ventana
            CargarEstudiantes(); // Cargar la lista de estudiantes
            CargarCursos(); // Cargar la lista de cursos
        }

        // Método para cargar las matriculaciones existentes en el ComboBox
        private void CargarMatriculaciones()
        {
            try
            {
                using (var db = new GestionColegioContext())
                {
                    var matriculaciones = db.Matriculaciones
                        .Select(m => new
                        {
                            m.EstudianteId,
                            m.CursoId,
                            Matricula = $"Estudiante: {m.Estudiante.Nombre} {m.Estudiante.Apellido} - Curso: {m.Curso.NombreCurso}"
                        })
                        .ToList();

                    cmbMatriculaciones.ItemsSource = matriculaciones;
                    cmbMatriculaciones.DisplayMemberPath = "Matricula";
                    cmbMatriculaciones.SelectedValuePath = "EstudianteId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las matriculaciones: " + ex.Message);
            }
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

        // Método para cargar la lista de cursos en el ComboBox
        private void CargarCursos()
        {
            try
            {
                using (var db = new GestionColegioContext())
                {
                    var cursos = db.Cursos
                        .Select(c => new { c.Id, c.NombreCurso })
                        .ToList();

                    cmbCursos.ItemsSource = cursos;
                    cmbCursos.DisplayMemberPath = "NombreCurso";
                    cmbCursos.SelectedValuePath = "Id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los cursos: " + ex.Message);
            }
        }

        // Método que se ejecuta cuando se selecciona una matriculación en el ComboBox
        private void CmbMatriculaciones_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbMatriculaciones.SelectedValue == null) return;

            int estudianteId = (int)cmbMatriculaciones.SelectedValue;

            try
            {
                using (var db = new GestionColegioContext())
                {
                    var matriculacion = db.Matriculaciones.FirstOrDefault(m => m.EstudianteId == estudianteId);

                    if (matriculacion != null)
                    {
                        cmbEstudiantes.SelectedValue = matriculacion.EstudianteId;
                        cmbCursos.SelectedValue = matriculacion.CursoId;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener los datos de la matriculación: " + ex.Message);
            }
        }

        // Método para modificar una matriculación existente
        private void BtnModificar_Click(object sender, RoutedEventArgs e)
        {
            if (cmbMatriculaciones.SelectedValue == null || cmbEstudiantes.SelectedValue == null || cmbCursos.SelectedValue == null)
            {
                MessageBox.Show("Por favor, selecciona una matriculación, un estudiante y un curso.");
                return;
            }

            int estudianteId = (int)cmbMatriculaciones.SelectedValue;
            int nuevoEstudianteId = (int)cmbEstudiantes.SelectedValue;
            int nuevoCursoId = (int)cmbCursos.SelectedValue;

            try
            {
                using (var db = new GestionColegioContext())
                {
                    var matriculacion = db.Matriculaciones.FirstOrDefault(m => m.EstudianteId == estudianteId);

                    if (matriculacion != null)
                    {
                        // Eliminar la matriculación anterior
                        db.Matriculaciones.Remove(matriculacion);
                        db.SaveChanges();

                        // Crear nueva matriculación con los datos actualizados
                        var nuevaMatriculacion = new Matriculacion
                        {
                            EstudianteId = nuevoEstudianteId,
                            CursoId = nuevoCursoId,
                            FechaMatriculacion = DateTime.Now
                        };

                        db.Matriculaciones.Add(nuevaMatriculacion);
                        db.SaveChanges();

                        MessageBox.Show("Matriculación modificada correctamente.");

                        // Recargar la lista de matriculaciones
                        CargarMatriculaciones();
                    }
                    else
                    {
                        MessageBox.Show("La matriculación seleccionada no existe.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar la matriculación: " + ex.Message);
            }
        }

        // Método para cerrar la ventana
        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
