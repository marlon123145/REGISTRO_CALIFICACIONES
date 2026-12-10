
using System.Drawing;
using System.Windows.Forms;

namespace REGISTRO_CALIFICACIONES
{
    partial class frmNotas
    {
        private System.ComponentModel.IContainer components = null;

        
        private Panel pnlEncabezado;
        private Panel pnlResultado;
        private Panel pnlBotones;

        
        private GroupBox grpEstudiante;
        private GroupBox grpResumen;

        
        private TextBox txtMatricula;
        private TextBox txtNombre;
        private TextBox txtNota1;
        private TextBox txtNota2;
        private TextBox txtNota3;

        
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblMatricula;
        private Label lblNombre;
        private Label lblNota1;
        private Label lblNota2;
        private Label lblNota3;

        
        private Label lblPromedio;
        private Label lblEstado;

        
        private Label lblEstudiantes;
        private Label lblAprobados;
        private Label lblReprobados;
        private Label lblPromedioCurso;
        private Label lblPromedioMayor;

       
        private Button btnRegistrar;
        private Button btnNuevo;
        private Button btnResumen;
        private Button btnSalir;

      
        private ErrorProvider errorValidacion;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            pnlEncabezado = new Panel();
            pnlResultado = new Panel();
            pnlBotones = new Panel();

            grpEstudiante = new GroupBox();
            grpResumen = new GroupBox();

            txtMatricula = new TextBox();
            txtNombre = new TextBox();
            txtNota1 = new TextBox();
            txtNota2 = new TextBox();
            txtNota3 = new TextBox();

            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblMatricula = new Label();
            lblNombre = new Label();
            lblNota1 = new Label();
            lblNota2 = new Label();
            lblNota3 = new Label();

            lblPromedio = new Label();
            lblEstado = new Label();

            lblEstudiantes = new Label();
            lblAprobados = new Label();
            lblReprobados = new Label();
            lblPromedioCurso = new Label();
            lblPromedioMayor = new Label();

            btnRegistrar = new Button();
            btnNuevo = new Button();
            btnResumen = new Button();
            btnSalir = new Button();

            errorValidacion = new ErrorProvider(components);

            SuspendLayout();

      

            Name = "frmNotas";
            Text = "Registro de calificaciones";
            ClientSize = new Size(850, 580);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(240, 244, 248);

            Font = new System.Drawing.Font("Segoe UI", 10F);

            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

      

            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Location = new Point(15, 15);
            pnlEncabezado.Size = new Size(820, 95);
            pnlEncabezado.BackColor =
                Color.FromArgb(23, 54, 93);

            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "REGISTRO DE CALIFICACIONES";
            lblTitulo.Location = new Point(0, 15);
            lblTitulo.Size = new Size(820, 40);
            lblTitulo.ForeColor = Color.White;

            lblTitulo.Font = new System.Drawing.Font(
                "Segoe UI", 22F, FontStyle.Bold);

            lblTitulo.TextAlign =
                ContentAlignment.MiddleCenter;

            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Text =
                "Control académico de estudiantes";

            lblSubtitulo.Location = new Point(0, 58);
            lblSubtitulo.Size = new Size(820, 25);
            lblSubtitulo.ForeColor = Color.White;

            lblSubtitulo.TextAlign =
                ContentAlignment.MiddleCenter;

            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Controls.Add(lblSubtitulo);

      

            grpEstudiante.Name = "grpEstudiante";
            grpEstudiante.Text = "Datos del estudiante";
            grpEstudiante.Location = new Point(15, 125);
            grpEstudiante.Size = new Size(820, 155);
            grpEstudiante.BackColor = Color.White;
            grpEstudiante.TabIndex = 0;

      

            lblMatricula.Name = "lblMatricula";
            lblMatricula.Text = "Matrícula:";
            lblMatricula.Location = new Point(20, 30);
            lblMatricula.AutoSize = true;

            txtMatricula.Name = "txtMatricula";
            txtMatricula.Location = new Point(20, 55);
            txtMatricula.Size = new Size(220, 27);
            txtMatricula.TabIndex = 0;

      

            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre completo:";
            lblNombre.Location = new Point(280, 30);
            lblNombre.AutoSize = true;

            txtNombre.Name = "txtNombre";
            txtNombre.Location = new Point(280, 55);
            txtNombre.Size = new Size(500, 27);
            txtNombre.TabIndex = 1;

       

            lblNota1.Name = "lblNota1";
            lblNota1.Text = "Nota 1:";
            lblNota1.Location = new Point(20, 95);
            lblNota1.AutoSize = true;

            txtNota1.Name = "txtNota1";
            txtNota1.Location = new Point(20, 118);
            txtNota1.Size = new Size(220, 27);
            txtNota1.TabIndex = 2;

       

            lblNota2.Name = "lblNota2";
            lblNota2.Text = "Nota 2:";
            lblNota2.Location = new Point(280, 95);
            lblNota2.AutoSize = true;

            txtNota2.Name = "txtNota2";
            txtNota2.Location = new Point(280, 118);
            txtNota2.Size = new Size(220, 27);
            txtNota2.TabIndex = 3;

       

            lblNota3.Name = "lblNota3";
            lblNota3.Text = "Nota 3:";
            lblNota3.Location = new Point(540, 95);
            lblNota3.AutoSize = true;

            txtNota3.Name = "txtNota3";
            txtNota3.Location = new Point(540, 118);
            txtNota3.Size = new Size(240, 27);
            txtNota3.TabIndex = 4;

            grpEstudiante.Controls.Add(lblMatricula);
            grpEstudiante.Controls.Add(txtMatricula);
            grpEstudiante.Controls.Add(lblNombre);
            grpEstudiante.Controls.Add(txtNombre);
            grpEstudiante.Controls.Add(lblNota1);
            grpEstudiante.Controls.Add(txtNota1);
            grpEstudiante.Controls.Add(lblNota2);
            grpEstudiante.Controls.Add(txtNota2);
            grpEstudiante.Controls.Add(lblNota3);
            grpEstudiante.Controls.Add(txtNota3);

       

            pnlResultado.Name = "pnlResultado";
            pnlResultado.Location = new Point(15, 295);
            pnlResultado.Size = new Size(820, 65);

            pnlResultado.BackColor =
                Color.FromArgb(220, 232, 245);

            lblPromedio.Name = "lblPromedio";
            lblPromedio.Text = "Promedio: 0.00";
            lblPromedio.Location = new Point(20, 20);
            lblPromedio.AutoSize = true;

            lblPromedio.Font = new System.Drawing.Font(
                "Segoe UI", 14F, FontStyle.Bold);

            lblPromedio.ForeColor =
                Color.FromArgb(23, 54, 93);

            lblEstado.Name = "lblEstado";
            lblEstado.Text = "Estado: Pendiente";
            lblEstado.Location = new Point(420, 20);
            lblEstado.AutoSize = true;

            lblEstado.Font = new System.Drawing.Font(
                "Segoe UI", 14F, FontStyle.Bold);

            lblEstado.ForeColor = Color.DimGray;

            pnlResultado.Controls.Add(lblPromedio);
            pnlResultado.Controls.Add(lblEstado);

       

            grpResumen.Name = "grpResumen";
            grpResumen.Text = "Resumen del curso";
            grpResumen.Location = new Point(15, 375);
            grpResumen.Size = new Size(820, 125);
            grpResumen.BackColor = Color.White;

            lblEstudiantes.Name = "lblEstudiantes";
            lblEstudiantes.Text = "Estudiantes: 0";
            lblEstudiantes.Location = new Point(20, 30);
            lblEstudiantes.AutoSize = true;

            lblAprobados.Name = "lblAprobados";
            lblAprobados.Text = "Aprobados: 0";
            lblAprobados.Location = new Point(300, 30);
            lblAprobados.AutoSize = true;
            lblAprobados.ForeColor = Color.SeaGreen;

            lblReprobados.Name = "lblReprobados";
            lblReprobados.Text = "Reprobados: 0";
            lblReprobados.Location = new Point(560, 30);
            lblReprobados.AutoSize = true;
            lblReprobados.ForeColor = Color.Firebrick;

            lblPromedioCurso.Name = "lblPromedioCurso";
            lblPromedioCurso.Text =
                "Promedio del curso: 0.00";

            lblPromedioCurso.Location = new Point(20, 80);
            lblPromedioCurso.AutoSize = true;

            lblPromedioMayor.Name = "lblPromedioMayor";
            lblPromedioMayor.Text = "Promedio mayor: 0.00";
            lblPromedioMayor.Location = new Point(420, 80);
            lblPromedioMayor.AutoSize = true;

            grpResumen.Controls.Add(lblEstudiantes);
            grpResumen.Controls.Add(lblAprobados);
            grpResumen.Controls.Add(lblReprobados);
            grpResumen.Controls.Add(lblPromedioCurso);
            grpResumen.Controls.Add(lblPromedioMayor);

            

            pnlBotones.Name = "pnlBotones";
            pnlBotones.Location = new Point(15, 515);
            pnlBotones.Size = new Size(820, 50);
            pnlBotones.TabIndex = 1;

            

            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Text = "Registrar";
            btnRegistrar.Location = new Point(0, 5);
            btnRegistrar.Size = new Size(195, 40);

            btnRegistrar.BackColor =
                Color.FromArgb(23, 54, 93);

            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.TabIndex = 0;

            

            btnNuevo.Name = "btnNuevo";
            btnNuevo.Text = "Nuevo";
            btnNuevo.Location = new Point(208, 5);
            btnNuevo.Size = new Size(195, 40);
            btnNuevo.TabIndex = 1;

            

            btnResumen.Name = "btnResumen";
            btnResumen.Text = "Resumen";
            btnResumen.Location = new Point(416, 5);
            btnResumen.Size = new Size(195, 40);
            btnResumen.TabIndex = 2;

            

            btnSalir.Name = "btnSalir";
            btnSalir.Text = "Salir";
            btnSalir.Location = new Point(624, 5);
            btnSalir.Size = new Size(196, 40);
            btnSalir.TabIndex = 3;

            pnlBotones.Controls.Add(btnRegistrar);
            pnlBotones.Controls.Add(btnNuevo);
            pnlBotones.Controls.Add(btnResumen);
            pnlBotones.Controls.Add(btnSalir);

            

            errorValidacion.ContainerControl = this;

            errorValidacion.BlinkStyle =
                ErrorBlinkStyle.NeverBlink;

            

            Controls.Add(pnlEncabezado);
            Controls.Add(grpEstudiante);
            Controls.Add(pnlResultado);
            Controls.Add(grpResumen);
            Controls.Add(pnlBotones);

            ResumeLayout(false);
        }
    }
}
