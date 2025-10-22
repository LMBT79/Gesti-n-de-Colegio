using System;
using System.Windows;
using GestionColegio.Modelo;

namespace GestionColegio
{
    public partial class InsertarCurso : Window
    {
        public InsertarCurso()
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
                    string nombreCurso = txtNombreCurso.Text;
                    string descripcion = txtDescripcion.Text;

                    // Validar que el nombre del curso no esté vacío
                    if (string.IsNullOrWhiteSpace(nombreCurso))
                    {
                        MessageBox.Show("El nombre del curso no puede estar vacío.");
                        return;
                    }

                    // Crear un nuevo objeto Curso con los datos ingresados
                    var nuevoCurso = new Curso
                    {
                        NombreCurso = nombreCurso,
                        Descripcion = descripcion
                    };

                    // Insertar el nuevo curso en la base de datos
                    db.Cursos.Add(nuevoCurso);
                    db.SaveChanges();

                    MessageBox.Show("Curso insertado correctamente.");

                    // Limpiar los campos después de la inserción
                    txtNombreCurso.Clear();
                    txtDescripcion.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar el curso: " + ex.Message);
            }
        }
    }
}
