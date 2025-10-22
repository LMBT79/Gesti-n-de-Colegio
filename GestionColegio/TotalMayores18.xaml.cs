using System;
using System.Linq;
using System.Windows;
using GestionColegio.Modelo;

namespace GestionColegio
{
    public partial class TotalMayores18 : Window
    {
        public TotalMayores18()
        {
            InitializeComponent();
            ContarMayores18(); // Cargar el total de estudiantes mayores de 18 al abrir la ventana
        }

        // Método para contar cuántos estudiantes mayores de 18 existen en la base de datos
        private void ContarMayores18()
        {
            try
            {
                using (var db = new GestionColegioContext())
                {
                    int total = db.Estudiantes.Count(e => e.Edad > 18); // Contar los estudiantes mayores de 18 años
                    txtTotalMayores18.Text = $"Total de estudiantes mayores de 18: {total}"; // Mostrar el resultado en el TextBlock
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener el total de estudiantes mayores de 18: " + ex.Message);
            }
        }

        // Método para cerrar la ventana
        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
