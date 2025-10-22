using System;
using System.Windows;
using GestionColegio.Modelo;

namespace GestionColegio
{
    public partial class InsertarEstudiante : Window
    {
        public InsertarEstudiante()
        {
            InitializeComponent();
        }

        // Método que se ejecuta cuando se presiona el botón Insertar
        private void BtnInsertar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var db = new GestionColegioContext())
                {
                    // Obtener valores ingresados por el usuario en los TextBox
                    string nombre = txtNombre.Text;
                    string apellido = txtApellido.Text;

                    // Validar que la edad ingresada sea un número entero válido
                    if (!int.TryParse(txtEdad.Text, out int edad))
                    {
                        MessageBox.Show("Por favor, ingresa una edad válida.");
                        return;
                    }

                    // Crear un nuevo objeto Estudiante con los datos ingresados
                    var nuevoEstudiante = new Estudiante
                    {
                        Nombre = nombre,
                        Apellido = apellido,
                        Edad = edad
                    };

                    // Insertar el nuevo estudiante en la base de datos
                    db.Estudiantes.Add(nuevoEstudiante);
                    db.SaveChanges();

                    MessageBox.Show("Estudiante insertado correctamente.");

                    // Limpiar los campos después de la inserción
                    txtNombre.Clear();
                    txtApellido.Clear();
                    txtEdad.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar el estudiante: " + ex.Message);
            }
        }
    }
}
