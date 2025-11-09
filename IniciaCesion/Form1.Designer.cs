namespace IniciaCesion
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            btnsalir = new Button();
            btnlimpiar = new Button();
            btningresar = new Button();
            txtcontraseña = new TextBox();
            txtusuario = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnsalir);
            groupBox1.Controls.Add(btnlimpiar);
            groupBox1.Controls.Add(btningresar);
            groupBox1.Controls.Add(txtcontraseña);
            groupBox1.Controls.Add(txtusuario);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(19, 86);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(769, 343);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ingrese Los Dotos Requeridos";
            // 
            // btnsalir
            // 
            btnsalir.Location = new Point(372, 263);
            btnsalir.Name = "btnsalir";
            btnsalir.Size = new Size(124, 48);
            btnsalir.TabIndex = 3;
            btnsalir.Text = "Salir";
            btnsalir.UseVisualStyleBackColor = true;
            btnsalir.Click += btnsalir_Click;
            // 
            // btnlimpiar
            // 
            btnlimpiar.Location = new Point(609, 176);
            btnlimpiar.Name = "btnlimpiar";
            btnlimpiar.Size = new Size(124, 48);
            btnlimpiar.TabIndex = 3;
            btnlimpiar.Text = "Limpiar";
            btnlimpiar.UseVisualStyleBackColor = true;
            btnlimpiar.Click += btnlimpiar_Click;
            // 
            // btningresar
            // 
            btningresar.Location = new Point(609, 95);
            btningresar.Name = "btningresar";
            btningresar.Size = new Size(124, 48);
            btningresar.TabIndex = 3;
            btningresar.Text = "Ingresar";
            btningresar.UseVisualStyleBackColor = true;
            btningresar.Click += btningresar_Click;
            // 
            // txtcontraseña
            // 
            txtcontraseña.Location = new Point(320, 176);
            txtcontraseña.Name = "txtcontraseña";
            txtcontraseña.Size = new Size(231, 43);
            txtcontraseña.TabIndex = 2;
            // 
            // txtusuario
            // 
            txtusuario.Location = new Point(320, 95);
            txtusuario.Name = "txtusuario";
            txtusuario.Size = new Size(231, 43);
            txtusuario.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(80, 176);
            label3.Name = "label3";
            label3.Size = new Size(156, 38);
            label3.TabIndex = 1;
            label3.Text = "Contraseña";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(64, 90);
            label2.Name = "label2";
            label2.Size = new Size(210, 38);
            label2.TabIndex = 1;
            label2.Text = "Ingrese Usuario";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(31, 24);
            label1.Name = "label1";
            label1.Size = new Size(447, 54);
            label1.TabIndex = 1;
            label1.Text = "ACCESO RESTRINGIDO";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button btningresar;
        private TextBox txtcontraseña;
        private TextBox txtusuario;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnsalir;
        private Button btnlimpiar;
    }
}
