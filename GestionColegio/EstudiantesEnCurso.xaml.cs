using System;
using System.Linq;
using System.Windows;
using GestionColegio.Modelo;
using System.Collections.Generic;

namespace GestionColegio
{
    public partial class EstudiantesEnCurso : Window
    {
        public EstudiantesEnCurso()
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

        // Método que se ejecuta cuando se selecciona un curso en el ComboBox
        private void CmbCursos_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbCursos.SelectedValue == null) return;

            int cursoId = (int)cmbCursos.SelectedValue;

            try
            {
                using (var db = new GestionColegioContext())
                {
                    // Obtener los estudiantes matriculados en el curso seleccionado
                    var estudiantes = db.Matriculaciones
                        .Where(m => m.CursoId == cursoId)
                        .Select(m => m.Estudiante.Nombre + " " + m.Estudiante.Apellido)
                        .ToList();

                    // Mostrar los estudiantes en el ListBox
                    lstEstudiantes.ItemsSource = estudiantes;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener los estudiantes: " + ex.Message);
            }
        }

        // Método para cerrar la ventana
        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
