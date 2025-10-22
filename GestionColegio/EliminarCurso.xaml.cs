using System;
using System.Linq;
using System.Windows;
using GestionColegio.Modelo;

namespace GestionColegio
{
    public partial class EliminarCurso : Window
    {
        public EliminarCurso()
        {
            InitializeComponent();
            CargarCursos(); // Cargar la lista de cursos al abrir la ventana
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

        // Método para eliminar un curso y sus matriculaciones asociadas
        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (cmbCursos.SelectedValue == null)
            {
                MessageBox.Show("Por favor, selecciona un curso.");
                return;
            }

            int cursoId = (int)cmbCursos.SelectedValue;

            try
            {
                using (var db = new GestionColegioContext())
                {
                    var curso = db.Cursos.Find(cursoId);

                    if (curso != null)
                    {
                        // Eliminar primero las matriculaciones asociadas al curso
                        var matriculaciones = db.Matriculaciones.Where(m => m.CursoId == cursoId);
                        db.Matriculaciones.RemoveRange(matriculaciones);

                        // Luego eliminar el curso
                        db.Cursos.Remove(curso);

                        db.SaveChanges(); // Guardar cambios en la base de datos
                        MessageBox.Show("Curso eliminado correctamente junto con sus matriculaciones.");

                        // Recargar la lista de cursos
                        CargarCursos();
                    }
                    else
                    {
                        MessageBox.Show("El curso seleccionado no existe.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el curso: " + ex.Message);
            }
        }

        // Método para cerrar la ventana
        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
