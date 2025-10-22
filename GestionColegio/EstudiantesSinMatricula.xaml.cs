using System;
using System.Linq;
using System.Windows;
using GestionColegio.Modelo;

namespace GestionColegio
{
    public partial class EstudiantesSinMatricula : Window
    {
        public EstudiantesSinMatricula()
        {
            InitializeComponent();
            ContarEstudiantesSinMatricula(); // Cargar el total de estudiantes sin matrícula al abrir la ventana
        }

        // Método para contar cuántos estudiantes no están matriculados en ningún curso
        private void ContarEstudiantesSinMatricula()
        {
            try
            {
                using (var db = new GestionColegioContext())
                {
                    // Contar los estudiantes que no tienen ninguna matrícula registrada
                    int total = db.Estudiantes
                                  .Count(e => !db.Matriculaciones.Any(m => m.EstudianteId == e.Id));

                    // Mostrar el total de estudiantes sin matrícula en el TextBlock
                    txtEstudiantesSinMatricula.Text = $"Total de estudiantes sin matriculación: {total}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener el total de estudiantes sin matriculación: " + ex.Message);
            }
        }

        // Método para cerrar la ventana
        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
