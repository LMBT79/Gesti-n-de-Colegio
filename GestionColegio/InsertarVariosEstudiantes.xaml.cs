using System;
using System.Collections.Generic;
using System.Windows;
using GestionColegio.Modelo;

namespace GestionColegio
{
    public partial class InsertarVariosEstudiantes : Window
    {
        private List<Estudiante> listaEstudiantes = new List<Estudiante>(); // Lista temporal para almacenar los estudiantes antes de insertarlos

        public InsertarVariosEstudiantes()
        {
            InitializeComponent();
        }

        // Método para agregar un estudiante a la lista temporal antes de insertarlo en la base de datos
        private void BtnAgregarLista_Click(object sender, RoutedEventArgs e)
        {
            // Validar los datos ingresados
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            if (!int.TryParse(txtEdad.Text, out int edad))
            {
                MessageBox.Show("La edad debe ser un número válido.");
                return;
            }

            // Agregar el estudiante a la lista temporal
            var estudiante = new Estudiante
            {
                Nombre = nombre,
                Apellido = apellido,
                Edad = edad
            };

            listaEstudiantes.Add(estudiante);
            lstEstudiantes.Items.Add($"{nombre} {apellido}, {edad} años");

            // Limpiar los campos después de agregar el estudiante a la lista
            txtNombre.Clear();
            txtApellido.Clear();
            txtEdad.Clear();

            // Verificar si ya hay 5 estudiantes en la lista
            if (listaEstudiantes.Count >= 5)
            {
                MessageBox.Show("Has agregado 5 estudiantes. Ahora puedes insertarlos en la base de datos.");
            }
        }

        // Método para insertar todos los estudiantes de la lista en la base de datos
        private void BtnInsertarTodos_Click(object sender, RoutedEventArgs e)
        {
            if (listaEstudiantes.Count < 5)
            {
                MessageBox.Show("Debes agregar 5 estudiantes antes de insertarlos.");
                return;
            }

            try
            {
                using (var db = new GestionColegioContext())
                {
                    db.Estudiantes.AddRange(listaEstudiantes); // Agregar todos los estudiantes a la base de datos
                    db.SaveChanges(); // Guardar los cambios en la base de datos
                }

                MessageBox.Show("Los 5 estudiantes han sido insertados correctamente.");

                // Limpiar la lista y la interfaz gráfica
                listaEstudiantes.Clear();
                lstEstudiantes.Items.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar los estudiantes: " + ex.Message);
            }
        }
    }
}
