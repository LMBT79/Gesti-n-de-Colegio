using System;
using System.Collections.Generic;
using System.Windows;
using GestionColegio.Modelo;

namespace GestionColegio
{
    public partial class InsertarVariosCursos : Window
    {
        private List<Curso> listaCursos = new List<Curso>(); // Lista temporal para almacenar los cursos antes de insertarlos

        public InsertarVariosCursos()
        {
            InitializeComponent();
        }

        // Método para agregar un curso a la lista temporal antes de insertarlo en la base de datos
        private void BtnAgregarLista_Click(object sender, RoutedEventArgs e)
        {
            // Validar los datos ingresados
            string nombreCurso = txtNombreCurso.Text;
            string descripcionCurso = txtDescripcionCurso.Text;

            if (string.IsNullOrWhiteSpace(nombreCurso))
            {
                MessageBox.Show("El nombre del curso es obligatorio.");
                return;
            }

            // Agregar el curso a la lista temporal
            var curso = new Curso
            {
                NombreCurso = nombreCurso,
                Descripcion = descripcionCurso
            };

            listaCursos.Add(curso);
            lstCursos.Items.Add($"{nombreCurso}");

            // Limpiar los campos después de agregar el curso a la lista
            txtNombreCurso.Clear();
            txtDescripcionCurso.Clear();

            // Verificar si ya hay 7 cursos en la lista
            if (listaCursos.Count >= 7)
            {
                MessageBox.Show("Has agregado 7 cursos. Ahora puedes insertarlos en la base de datos.");
            }
        }

        // Método para insertar todos los cursos de la lista en la base de datos
        private void BtnInsertarTodos_Click(object sender, RoutedEventArgs e)
        {
            if (listaCursos.Count < 7)
            {
                MessageBox.Show("Debes agregar 7 cursos antes de insertarlos.");
                return;
            }

            try
            {
                using (var db = new GestionColegioContext())
                {
                    db.Cursos.AddRange(listaCursos); // Agregar todos los cursos a la base de datos
                    db.SaveChanges(); // Guardar los cambios en la base de datos
                }

                MessageBox.Show("Los 7 cursos han sido insertados correctamente.");

                // Limpiar la lista y la interfaz gráfica
                listaCursos.Clear();
                lstCursos.Items.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar los cursos: " + ex.Message);
            }
        }
    }
}
