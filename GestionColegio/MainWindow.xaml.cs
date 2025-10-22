using System.Windows;

namespace GestionColegio
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Métodos para abrir las ventanas correspondientes

        private void BtnInsertarEstudiante_Click(object sender, RoutedEventArgs e)
        {
            InsertarEstudiante ventana = new InsertarEstudiante();
            ventana.Show();
        }

        private void BtnInsertarCurso_Click(object sender, RoutedEventArgs e)
        {
            InsertarCurso ventana = new InsertarCurso();
            ventana.Show();
        }

        private void BtnInsertarMatriculacion_Click(object sender, RoutedEventArgs e)
        {
            InsertarMatriculacion ventana = new InsertarMatriculacion();
            ventana.Show();
        }

        private void BtnMatriculacionNuevoCurso_Click(object sender, RoutedEventArgs e)
        {
            InsertarMatriculacionNuevoCurso ventana = new InsertarMatriculacionNuevoCurso();
            ventana.Show();
        }

        private void BtnInsertarEstCursoMat_Click(object sender, RoutedEventArgs e)
        {
            InsertarEstudianteCursoMatriculacion ventana = new InsertarEstudianteCursoMatriculacion();
            ventana.Show();
        }

        private void BtnInsertarVariosEstudiantes_Click(object sender, RoutedEventArgs e)
        {
            InsertarVariosEstudiantes ventana = new InsertarVariosEstudiantes();
            ventana.Show();
        }

        private void BtnInsertarVariosCursos_Click(object sender, RoutedEventArgs e)
        {
            InsertarVariosCursos ventana = new InsertarVariosCursos();
            ventana.Show();
        }

        private void BtnAsignarCursosEstudiantes_Click(object sender, RoutedEventArgs e)
        {
            AsignarCursosEstudiantes ventana = new AsignarCursosEstudiantes();
            ventana.Show();
        }

        private void BtnTotalEstudiantes_Click(object sender, RoutedEventArgs e)
        {
            TotalEstudiantes ventana = new TotalEstudiantes();
            ventana.Show();
        }

        private void BtnMayores18_Click(object sender, RoutedEventArgs e)
        {
            Mayores18 ventana = new Mayores18();
            ventana.Show();
        }

        private void BtnTotalMayores18_Click(object sender, RoutedEventArgs e)
        {
            TotalMayores18 ventana = new TotalMayores18();
            ventana.Show();
        }

        private void BtnEstudiantesSinMatricula_Click(object sender, RoutedEventArgs e)
        {
            EstudiantesSinMatricula ventana = new EstudiantesSinMatricula();
            ventana.Show();
        }

        private void BtnEstudiantesSegundoCurso_Click(object sender, RoutedEventArgs e)
        {
            EstudiantesSegundoCurso ventana = new EstudiantesSegundoCurso();
            ventana.Show();
        }

        private void BtnCursosDeEstudiante_Click(object sender, RoutedEventArgs e)
        {
            CursosDeEstudiante ventana = new CursosDeEstudiante();
            ventana.Show();
        }

        private void BtnEstudiantesPorCurso_Click(object sender, RoutedEventArgs e)
        {
            EstudiantesPorCurso ventana = new EstudiantesPorCurso();
            ventana.Show();
        }

        private void BtnEstudiantesEnCurso_Click(object sender, RoutedEventArgs e)
        {
            EstudiantesEnCurso ventana = new EstudiantesEnCurso();
            ventana.Show();
        }

        private void BtnActualizarEstudiante_Click(object sender, RoutedEventArgs e)
        {
            ActualizarEstudiante ventana = new ActualizarEstudiante();
            ventana.Show();
        }

        private void BtnEliminarCurso_Click(object sender, RoutedEventArgs e)
        {
            EliminarCurso ventana = new EliminarCurso();
            ventana.Show();
        }

        private void BtnModificarMatriculacion_Click(object sender, RoutedEventArgs e)
        {
            ModificarMatriculacion ventana = new ModificarMatriculacion();
            ventana.Show();
        }
    }
}
