using System;
using System.Linq;
using System.Windows;
using GestionColegio.Modelo;

namespace GestionColegio
{
    public partial class Mayores18 : Window
    {
        public Mayores18()
        {
            InitializeComponent();
            CargarEstudiantesMayores(); // Cargar la lista de estudiantes mayores de 18 al abrir la ventana
        }

        // Método para cargar la lista de estudiantes mayores de 18 años
        private void CargarEstudiantesMayores()
        {
            try
            {
                using (var db = new GestionColegioContext())
                {
                    var estudiantesMayores = db.Estudiantes
                        .Where(e => e.Edad > 18)
                        .Select(e => $"{e.Nombre} {e.Apellido}")
                        .ToList();

                    lstMayores18.ItemsSource = estudiantesMayores;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los estudiantes: " + ex.Message);
            }
        }

        // Método para cerrar la ventana
        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
