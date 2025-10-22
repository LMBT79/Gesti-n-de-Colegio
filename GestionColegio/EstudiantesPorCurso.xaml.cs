using System;
using System.Linq;
using System.Windows;
using GestionColegio.Modelo;

namespace GestionColegio
{
    public partial class EstudiantesPorCurso : Window
    {
        public EstudiantesPorCurso()
        {
            InitializeComponent();
            CargarEstudiantesPorCurso(); // Cargar los datos al abrir la ventana
        }

        // Método para cargar la cantidad de estudiantes por curso
        private void CargarEstudiantesPorCurso()
        {
            try
            {
                using (var db = new GestionColegioContext())
                {
                    // Consulta para obtener la cantidad de estudiantes por curso
                    var datos = db.Cursos
                        .Select(c => new
                        {
                            Curso = c.NombreCurso, // Nombre del curso
                            TotalEstudiantes = db.Matriculaciones.Count(m => m.CursoId == c.Id) // Total de estudiantes matriculados en ese curso
                        })
                        .ToList();

                    // Mostrar los datos en el DataGrid
                    dgEstudiantesPorCurso.ItemsSource = datos;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener los datos: " + ex.Message);
            }
        }

        // Método para cerrar la ventana
        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
