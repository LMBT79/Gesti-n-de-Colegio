using System;
using System.Linq;
using System.Windows;
using GestionColegio.Modelo;

namespace GestionColegio
{
    public partial class EstudiantesSegundoCurso : Window
    {
        public EstudiantesSegundoCurso()
        {
            InitializeComponent();
            ContarEstudiantesSegundoCurso(); // Cargar el total de estudiantes al abrir la ventana
        }

        // Método para contar cuántos estudiantes están matriculados en el segundo curso
        private void ContarEstudiantesSegundoCurso()
        {
            try
            {
                using (var db = new GestionColegioContext())
                {
                    // Suponemos que el curso con ID=2 corresponde al "segundo curso"
                    int total = db.Matriculaciones.Count(m => m.CursoId == 2);

                    // Mostrar el total de estudiantes en el TextBlock
                    txtEstudiantesSegundoCurso.Text = $"Total de estudiantes en el segundo curso: {total}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener el total de estudiantes en el segundo curso: " + ex.Message);
            }
        }

        // Método para cerrar la ventana
        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
