namespace UniversidadApp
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
            components = new System.ComponentModel.Container();
            dgvEstudiante = new DataGridView();
            btnCargar = new Button();
            lblNombre = new Label();
            lblApellido = new Label();
            lblCorreo = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtCorreo = new TextBox();
            btnAgregar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEstudiante).BeginInit();
            SuspendLayout();
            // 
            // dgvEstudiante
            // 
            dgvEstudiante.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstudiante.Location = new Point(53, 54);
            dgvEstudiante.Name = "dgvEstudiante";
            dgvEstudiante.Size = new Size(318, 150);
            dgvEstudiante.TabIndex = 0;
            dgvEstudiante.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(53, 224);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(136, 23);
            btnCargar.TabIndex = 1;
            btnCargar.Text = "Cargar Estudiante ";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(405, 68);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre:";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(405, 109);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(54, 15);
            lblApellido.TabIndex = 4;
            lblApellido.Text = "Apellido:";
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(405, 150);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(46, 15);
            lblCorreo.TabIndex = 5;
            lblCorreo.Text = "Correo:";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(479, 54);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(179, 23);
            txtNombre.TabIndex = 7;
            txtNombre.TextChanged += textBox1_TextChanged;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(479, 101);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(179, 23);
            txtApellido.TabIndex = 8;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(479, 147);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(179, 23);
            txtCorreo.TabIndex = 9;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(542, 215);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(116, 23);
            btnAgregar.TabIndex = 10;
            btnAgregar.Text = "Agregar Estudiante";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAgregar);
            Controls.Add(txtCorreo);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(lblCorreo);
            Controls.Add(lblApellido);
            Controls.Add(lblNombre);
            Controls.Add(btnCargar);
            Controls.Add(dgvEstudiante);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEstudiante).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvEstudiante;
        private Button btnCargar;
        private Label label1;
        private Label lblNombre;
        private Label lblApellido;
        private Label lblCorreo;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtCorreo;
        private Button btnAgregar;
    }
}
