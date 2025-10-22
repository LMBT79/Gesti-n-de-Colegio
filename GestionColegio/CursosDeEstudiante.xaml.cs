using System;
using System.Linq;
using System.Windows;
using GestionColegio.Modelo;
using System.Collections.Generic;

namespace GestionColegio
{
    public partial class CursosDeEstudiante : Window
    {
        public CursosDeEstudiante()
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
                    // Obtener los cursos en los que está matriculado el estudiante seleccionado
                    var cursos = db.Matriculaciones
                        .Where(m => m.EstudianteId == estudianteId)
                        .Select(m => m.Curso.NombreCurso)
                        .ToList();

                    // Mostrar los cursos en el ListBox
                    lstCursos.ItemsSource = cursos;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener los cursos: " + ex.Message);
            }
        }

        // Método para cerrar la ventana
        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
