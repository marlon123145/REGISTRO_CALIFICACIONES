
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace REGISTRO_CALIFICACIONES
{
    public partial class frmNotas : Form
    {
        
        private int cantidadEstudiantes = 0;
        private int cantidadAprobados = 0;
        private int cantidadReprobados = 0;

        
        private decimal sumaPromedios = 0m;
        private decimal promedioMayor = 0m;

        private const decimal NOTA_APROBACION = 70m;

        public frmNotas()
        {
            InitializeComponent();

            
            btnRegistrar.Click += btnRegistrar_Click;
            btnNuevo.Click += btnNuevo_Click;
            btnResumen.Click += btnResumen_Click;
            btnSalir.Click += btnSalir_Click;

            FormClosing += frmNotas_FormClosing;
        }

        

        private bool ValidarNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return false;
            }

            foreach (char caracter in nombre)
            {
                if (!char.IsLetter(caracter) &&
                    caracter != ' ')
                {
                    return false;
                }
            }

            return true;
        }

        

        private bool ValidarNota(
            TextBox campo, out decimal nota)
        {
            if (!decimal.TryParse(
                campo.Text,
                NumberStyles.AllowDecimalPoint |
                NumberStyles.AllowLeadingSign |
                NumberStyles.AllowLeadingWhite |
                NumberStyles.AllowTrailingWhite,
                CultureInfo.CurrentCulture,
                out nota))
            {
                errorValidacion.SetError(
                    campo, "Ingrese una nota numérica.");

                return false;
            }

            if (nota < 0 || nota > 100)
            {
                errorValidacion.SetError(
                    campo, "La nota debe estar entre 0 y 100.");

                return false;
            }

            return true;
        }

        

        private bool ValidarCampos(
            out decimal nota1,
            out decimal nota2,
            out decimal nota3)
        {
            errorValidacion.Clear();

            bool datosValidos = true;

         

            if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            {
                errorValidacion.SetError(
                    txtMatricula, "Ingrese la matrícula.");

                datosValidos = false;
            }

            

            if (!ValidarNombre(txtNombre.Text))
            {
                errorValidacion.SetError(
                    txtNombre,
                    "Ingrese un nombre sin números ni símbolos.");

                datosValidos = false;
            }

            

            if (!ValidarNota(txtNota1, out nota1))
            {
                datosValidos = false;
            }

            

            if (!ValidarNota(txtNota2, out nota2))
            {
                datosValidos = false;
            }

            

            if (!ValidarNota(txtNota3, out nota3))
            {
                datosValidos = false;
            }

            return datosValidos;
        }

        

        private void btnRegistrar_Click(
            object sender, EventArgs e)
        {
            decimal nota1;
            decimal nota2;
            decimal nota3;

           

            if (!ValidarCampos(
                out nota1, out nota2, out nota3))
            {
                MessageBox.Show(
                    "Existen campos inválidos. Revise los datos.",
                    "Error de validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

           

            decimal promedio =
                (nota1 + nota2 + nota3) / 3m;

           

            cantidadEstudiantes++;
            sumaPromedios += promedio;

           

            if (promedio > promedioMayor)
            {
                promedioMayor = promedio;
            }

           

            lblPromedio.Text =
                "Promedio: " + FormatoNota(promedio);

           

            if (promedio >= NOTA_APROBACION)
            {
                cantidadAprobados++;

                lblEstado.Text = "Estado: Aprobado";
                lblEstado.ForeColor = Color.SeaGreen;
            }
            else
            {
                cantidadReprobados++;

                lblEstado.Text = "Estado: Reprobado";
                lblEstado.ForeColor = Color.Firebrick;
            }

           

            ActualizarResumen();

           

            btnRegistrar.Enabled = false;

           

            grpEstudiante.Enabled = false;

           

            if (promedio < NOTA_APROBACION)
            {
                MessageBox.Show(
                    "El estudiante ha reprobado.\n" +
                    "Su promedio es: " + FormatoNota(promedio),
                    "Estudiante reprobado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        

        private decimal ObtenerPromedioCurso()
        {
            if (cantidadEstudiantes == 0)
            {
                return 0m;
            }

            return sumaPromedios / cantidadEstudiantes;
        }

        

        private void ActualizarResumen()
        {
            lblEstudiantes.Text =
                "Estudiantes: " + cantidadEstudiantes;

            lblAprobados.Text =
                "Aprobados: " + cantidadAprobados;

            lblReprobados.Text =
                "Reprobados: " + cantidadReprobados;

            lblPromedioCurso.Text =
                "Promedio del curso: " +
                FormatoNota(ObtenerPromedioCurso());

            lblPromedioMayor.Text =
                "Promedio mayor: " +
                FormatoNota(promedioMayor);
        }

        

        private string FormatoNota(decimal nota)
        {
            return nota.ToString(
                "F2", CultureInfo.InvariantCulture);
        }

        

        private void btnNuevo_Click(
            object sender, EventArgs e)
        {
            grpEstudiante.Enabled = true;

            txtMatricula.Clear();
            txtNombre.Clear();
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();

            errorValidacion.Clear();

            lblPromedio.Text = "Promedio: 0.00";

            lblEstado.Text = "Estado: Pendiente";
            lblEstado.ForeColor = Color.DimGray;

            btnRegistrar.Enabled = true;

            txtMatricula.Focus();
        }

        

        private void btnResumen_Click(
            object sender, EventArgs e)
        {
            if (cantidadEstudiantes == 0)
            {
                MessageBox.Show(
                    "Todavía no hay estudiantes registrados.",
                    "Resumen del curso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string resumen =
                "RESUMEN GENERAL DEL CURSO\n\n" +

                "Estudiantes registrados: " +
                cantidadEstudiantes + "\n\n" +

                "Aprobados: " +
                cantidadAprobados + "\n" +

                "Reprobados: " +
                cantidadReprobados + "\n\n" +

                "Promedio del curso: " +
                FormatoNota(ObtenerPromedioCurso()) + "\n" +

                "Promedio mayor: " +
                FormatoNota(promedioMayor);

            MessageBox.Show(
                resumen,
                "Resumen del curso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        

        private void btnSalir_Click(
            object sender, EventArgs e)
        {
            Close();
        }

        

        private void frmNotas_FormClosing(
            object sender, FormClosingEventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
