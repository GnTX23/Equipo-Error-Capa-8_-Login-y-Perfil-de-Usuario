

using System;

using System.Drawing;

using System.Windows.Forms;


namespace PerfilUsuario
{
    // Declara una clase pública llamada FormPerfil que hereda de Form (ventana)
    public class FormPerfil : Form
    {
        // Declaración de controles privados (solo accesibles dentro de esta clase)

        
        private Label lblTitulo;
        private Label lblNombre;
        private Label lblEmail;
        private Label lblTelefono;
        private Label lblFechaNacimiento;
        private TextBox txtNombre;
        private TextBox txtEmail;
        private TextBox txtTelefono;
        private DateTimePicker dtpFechaNacimiento;
        private Button btnGuardar;
        private Button btnCancelar;
        private PictureBox pbFotoPerfil;

        // Constructor de la clase (se ejecuta al crear el formulario)
        public FormPerfil()
        {
            // Llama al método que inicializa todos los componentes
            InitializeComponent();
        }

        // Método que configura todos los controles del formulario
        private void InitializeComponent()
        {
            // Establece el texto de la barra de título de la ventana
            this.Text = "Perfil de Usuario";
            // Define el tamaño de la ventana: 500 píxeles de ancho x 550 de alto
            this.Size = new Size(500, 550);
            // Hace que la ventana aparezca centrada en la pantalla
            this.StartPosition = FormStartPosition.CenterScreen;
            // Establece un borde fijo (no se puede redimensionar)
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            // Desactiva el botón de maximizar
            this.MaximizeBox = false;

            // Crea e inicializa el label del título
            lblTitulo = new Label
            {
                // Texto que se mostrará
                Text = "PERFIL DE USUARIO",
                // Fuente Arial, tamaño 16, en negrita
                Font = new Font("Arial", 16, FontStyle.Bold),
                // Posición: 120 píxeles desde la izquierda, 20 desde arriba
                Location = new Point(120, 20),
                // Tamaño del control: 250 de ancho x 30 de alto
                Size = new Size(250, 30),
                // Alinea el texto al centro
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Crea el cuadro para la foto de perfil
            pbFotoPerfil = new PictureBox
            {
                // Posición en el formulario
                Location = new Point(180, 60),
                // Tamaño: 120x120 píxeles (cuadrado)
                Size = new Size(120, 120),
                // Borde simple alrededor de la imagen
                BorderStyle = BorderStyle.FixedSingle,
                // Color de fondo gris claro
                BackColor = Color.LightGray,
                // Centra la imagen dentro del control
                SizeMode = PictureBoxSizeMode.CenterImage
            };

            // Crea la etiqueta "Nombre Completo:"
            lblNombre = new Label
            {
                // Texto de la etiqueta
                Text = "Nombre Completo:",
                // Posición: 50 píxeles desde la izquierda, 210 desde arriba
                Location = new Point(50, 210),
                // Tamaño del label
                Size = new Size(120, 20)
            };

            // Crea la caja de texto para el nombre
            txtNombre = new TextBox
            {
                // Posición del control
                Location = new Point(180, 208),
                // Tamaño: 250 de ancho x 20 de alto
                Size = new Size(250, 20),
                // Fuente del texto que escribirá el usuario
                Font = new Font("Arial", 10)
            };

            // Crea la etiqueta "Correo Electrónico:"
            lblEmail = new Label
            {
                Text = "Correo Electrónico:",
                Location = new Point(50, 250),
                Size = new Size(120, 20)
            };

            // Crea la caja de texto para el email
            txtEmail = new TextBox
            {
                Location = new Point(180, 248),
                Size = new Size(250, 20),
                Font = new Font("Arial", 10)
            };

            // Crea la etiqueta "Teléfono:"
            lblTelefono = new Label
            {
                Text = "Teléfono:",
                Location = new Point(50, 290),
                Size = new Size(120, 20)
            };

            // Crea la caja de texto para el teléfono
            txtTelefono = new TextBox
            {
                Location = new Point(180, 288),
                Size = new Size(250, 20),
                Font = new Font("Arial", 10)
            };

            // Crea la etiqueta "Fecha de Nacimiento:"
            lblFechaNacimiento = new Label
            {
                Text = "Fecha de Nacimiento:",
                Location = new Point(50, 330),
                Size = new Size(130, 20)
            };

            // Crea el selector de fecha
            dtpFechaNacimiento = new DateTimePicker
            {
                Location = new Point(180, 328),
                Size = new Size(250, 20),
                // Formato corto de fecha (día/mes/año)
                Format = DateTimePickerFormat.Short
            };

            // Crea el botón "Guardar"
            btnGuardar = new Button
            {
                // Texto del botón
                Text = "Guardar",
                // Posición en el formulario
                Location = new Point(150, 400),
                // Tamaño del botón
                Size = new Size(100, 35),
                // Color de fondo azul (RGB: 0, 122, 204)
                BackColor = Color.FromArgb(0, 122, 204),
                // Color del texto: blanco
                ForeColor = Color.White,
                // Estilo plano (sin efecto 3D)
                FlatStyle = FlatStyle.Flat,
                // Fuente del texto en negrita
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            // Asocia el evento Click con el método BtnGuardar_Click
            btnGuardar.Click += BtnGuardar_Click;

            // Crea el botón "Cancelar"
            btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(270, 400),
                Size = new Size(100, 35),
                // Color de fondo gris
                BackColor = Color.Gray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            // Asocia el evento Click con el método BtnCancelar_Click
            btnCancelar.Click += BtnCancelar_Click;

            // Agrega todos los controles a la colección de controles del formulario
            // Esto hace que los controles sean visibles en la ventana
            this.Controls.Add(lblTitulo);
            this.Controls.Add(pbFotoPerfil);
            this.Controls.Add(lblNombre);
            this.Controls.Add(txtNombre);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(lblTelefono);
            this.Controls.Add(txtTelefono);
            this.Controls.Add(lblFechaNacimiento);
            this.Controls.Add(dtpFechaNacimiento);
            this.Controls.Add(btnGuardar);
            this.Controls.Add(btnCancelar);
        }

        // Método que se ejecuta cuando se hace clic en el botón "Guardar"
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            // Validación: verifica si el campo de nombre está vacío o solo tiene espacios
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                // Muestra un mensaje de advertencia al usuario
                MessageBox.Show("Por favor, ingrese su nombre.", "Campo requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                // Sale del método sin continuar (no guarda nada)
                return;
            }

            // Validación: verifica si el campo de email está vacío
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                // Muestra mensaje de advertencia
                MessageBox.Show("Por favor, ingrese su correo electrónico.", "Campo requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                // Sale del método
                return;
            }

            // Crea un mensaje con todos los datos ingresados
            // El símbolo $ permite insertar variables dentro del texto con {}
            // \n crea una nueva línea
            string mensaje = $"Perfil guardado:\n\n" +
                           $"Nombre: {txtNombre.Text}\n" +
                           $"Email: {txtEmail.Text}\n" +
                           $"Teléfono: {txtTelefono.Text}\n" +
                           $"Fecha de Nacimiento: {dtpFechaNacimiento.Value.ToShortDateString()}";

            // Muestra el mensaje de confirmación con ícono de información
            MessageBox.Show(mensaje, "Perfil Guardado",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Método que se ejecuta cuando se hace clic en el botón "Cancelar"
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            // Muestra un cuadro de diálogo de confirmación con botones Sí/No
            DialogResult result = MessageBox.Show(
                "¿Está seguro de que desea cancelar?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            // Si el usuario hace clic en "Sí"
            if (result == DialogResult.Yes)
            {
                // Cierra el formulario
                this.Close();
            }
            // Si hace clic en "No", no hace nada (continúa en el formulario)
        }

        // Punto de entrada de la aplicación (método Main)
        // [STAThread] indica que el modelo de subprocesos es Single-Threaded Apartment
        [STAThread]
        static void Main()
        {
            // Habilita estilos visuales de Windows (aspecto moderno)
            Application.EnableVisualStyles();
            // Establece el renderizado de texto compatible
            Application.SetCompatibleTextRenderingDefault(false);
            // Inicia la aplicación mostrando el formulario FormPerfil
            // El programa se mantiene ejecutando hasta que se cierre el formulario
            Application.Run(new FormPerfil());
        }
    } 
} 