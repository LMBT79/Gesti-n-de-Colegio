using System;
using System.Linq;
using System.Windows;
using GestionColegio.Modelo;
using System.Collections.Generic;

namespace GestionColegio
{
    public partial class AsignarCursosEstudiantes : Window
    {
        public AsignarCursosEstudiantes()
        {
            InitializeComponent();
            CargarDatos(); // Cargar los datos al iniciar la ventana
        }

        // Método para cargar estudiantes y cursos en los ListBox
        private void CargarDatos()
        {
            try
            {
                using (var db = new GestionColegioContext())
                {
                    // Cargar estudiantes en el ListBox
                    lstEstudiantes.ItemsSource = db.Estudiantes
                        .Select(e => new { e.Id, NombreCompleto = e.Nombre + " " + e.Apellido })
                        .ToList();
                    lstEstudiantes.DisplayMemberPath = "NombreCompleto";
                    lstEstudiantes.SelectedValuePath = "Id";

                    // Cargar cursos en el ListBox
                    lstCursos.ItemsSource = db.Cursos
                        .Select(c => new { c.Id, c.NombreCurso })
                        .ToList();
                    lstCursos.DisplayMemberPath = "NombreCurso";
                    lstCursos.SelectedValuePath = "Id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
        }

        // Método para asignar cursos a estudiantes seleccionados
        private void BtnAsignarCursos_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Verifica que se hayan seleccionado al menos 4 estudiantes y 3 cursos
                if (lstEstudiantes.SelectedItems.Count < 4 || lstCursos.SelectedItems.Count < 3)
                {
                    MessageBox.Show("Debes seleccionar al menos 4 estudiantes y 3 cursos.");
                    return;
                }

                using (var db = new GestionColegioContext())
                {
                    List<Matriculacion> nuevasMatriculaciones = new List<Matriculacion>();

                    // Recorrer los estudiantes seleccionados
                    foreach (var estudiante in lstEstudiantes.SelectedItems)
                    {
                        int estudianteID = (int)(estudiante as dynamic).Id;

                        // Recorrer los cursos seleccionados
                        foreach (var curso in lstCursos.SelectedItems)
                        {
                            int cursoID = (int)(curso as dynamic).Id;

                            // Verificar si ya existe la matriculación para evitar duplicados
                            bool existe = db.Matriculaciones.Any(m => m.EstudianteId == estudianteID && m.CursoId == cursoID);

                            if (!existe)
                            {
                                // Agregar la nueva matriculación a la lista
                                nuevasMatriculaciones.Add(new Matriculacion
                                {
                                    EstudianteId = estudianteID,
                                    CursoId = cursoID,
                                    FechaMatriculacion = DateTime.Now
                                });
                            }
                        }
                    }

                    // Agregar todas las nuevas matriculaciones a la base de datos
                    db.Matriculaciones.AddRange(nuevasMatriculaciones);
                    db.SaveChanges();

                    MessageBox.Show("Matriculaciones asignadas correctamente.");

                    // Limpiar las selecciones de los ListBox
                    lstEstudiantes.SelectedItems.Clear();
                    lstCursos.SelectedItems.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al asignar los cursos: " + ex.Message);
            }
        }
    }
}
