using System;
using System.Linq;
using System.Windows;
using GestionColegio.Modelo;

namespace GestionColegio
{
    public partial class TotalEstudiantes : Window
    {
        public TotalEstudiantes()
        {
            InitializeComponent();
            ContarEstudiantes(); // Cargar el total de estudiantes al abrir la ventana
        }

        // Método para contar cuántos estudiantes existen en la base de datos
        private void ContarEstudiantes()
        {
            try
            {
                using (var db = new GestionColegioContext())
                {
                    int total = db.Estudiantes.Count(); // Contar el total de estudiantes registrados
                    txtTotalEstudiantes.Text = $"Total de estudiantes: {total}"; // Mostrar el resultado en el TextBlock
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener el total de estudiantes: " + ex.Message);
            }
        }

        // Método para cerrar la ventana
        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
