
namespace Proyecto_Veterinaria
{
    partial class FrmRegistrarVacuna
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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

        private Button GetBtnVolver()
        {
            return btnVolver;
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRegistrarVacuna));
            label1 = new Label();
            pictureBox4 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtNombreMascota = new TextBox();
            cmbTipoVacuna = new ComboBox();
            dtpFechaAplicacion = new DateTimePicker();
            dtpProximaDosis = new DateTimePicker();
            txtDosis = new TextBox();
            txtVeterinario = new TextBox();
            btnGuardarVacuna = new Button();
            btnEliminar = new Button();
            tablaVacunas = new DataGridView();
            btnVolver = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tablaVacunas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(40, 57, 70);
            label1.Location = new Point(172, 32);
            label1.Name = "label1";
            label1.Size = new Size(363, 47);
            label1.TabIndex = 0;
            label1.Text = "Registrar Vacuna ";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(576, 32);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(66, 64);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 11;
            pictureBox4.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(40, 57, 70);
            label2.Location = new Point(208, 121);
            label2.Name = "label2";
            label2.Size = new Size(219, 23);
            label2.TabIndex = 12;
            label2.Text = "Nombre de mascota:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(40, 57, 70);
            label3.Location = new Point(208, 168);
            label3.Name = "label3";
            label3.Size = new Size(167, 23);
            label3.TabIndex = 13;
            label3.Text = "Tipo de vacuna:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(40, 57, 70);
            label4.Location = new Point(208, 208);
            label4.Name = "label4";
            label4.Size = new Size(188, 23);
            label4.TabIndex = 14;
            label4.Text = "Fecha aplicación:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(40, 57, 70);
            label5.Location = new Point(208, 252);
            label5.Name = "label5";
            label5.Size = new Size(149, 23);
            label5.TabIndex = 15;
            label5.Text = "Próxima dosis:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(40, 57, 70);
            label6.Location = new Point(208, 289);
            label6.Name = "label6";
            label6.Size = new Size(66, 23);
            label6.TabIndex = 16;
            label6.Text = "Dosis:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(40, 57, 70);
            label7.Location = new Point(208, 333);
            label7.Name = "label7";
            label7.Size = new Size(122, 23);
            label7.TabIndex = 17;
            label7.Text = "Veterinario:";
            // 
            // txtNombreMascota
            // 
            txtNombreMascota.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombreMascota.Location = new Point(433, 121);
            txtNombreMascota.Name = "txtNombreMascota";
            txtNombreMascota.Size = new Size(209, 26);
            txtNombreMascota.TabIndex = 18;
            // 
            // cmbTipoVacuna
            // 
            cmbTipoVacuna.Font = new Font("Century Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbTipoVacuna.FormattingEnabled = true;
            cmbTipoVacuna.Items.AddRange(new object[] { "Parvovirus", "Rabia", "Moquillo", "Hepatitis", "Leptospirosis", "Desparasitación", "Triple Felina", "Cuádruple Canina" });
            cmbTipoVacuna.Location = new Point(433, 163);
            cmbTipoVacuna.Name = "cmbTipoVacuna";
            cmbTipoVacuna.Size = new Size(209, 29);
            cmbTipoVacuna.TabIndex = 19;
            // 
            // dtpFechaAplicacion
            // 
            dtpFechaAplicacion.CalendarFont = new Font("Century Gothic", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFechaAplicacion.CustomFormat = "dd/MM/yyyy hh:mm tt";
            dtpFechaAplicacion.Font = new Font("Century Gothic", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFechaAplicacion.Format = DateTimePickerFormat.Custom;
            dtpFechaAplicacion.Location = new Point(433, 206);
            dtpFechaAplicacion.Name = "dtpFechaAplicacion";
            dtpFechaAplicacion.Size = new Size(209, 30);
            dtpFechaAplicacion.TabIndex = 20;
            // 
            // dtpProximaDosis
            // 
            dtpProximaDosis.CalendarFont = new Font("Century Gothic", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpProximaDosis.CustomFormat = "dd/MM/yyyy hh:mm tt";
            dtpProximaDosis.Font = new Font("Century Gothic", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpProximaDosis.Format = DateTimePickerFormat.Custom;
            dtpProximaDosis.Location = new Point(433, 248);
            dtpProximaDosis.Name = "dtpProximaDosis";
            dtpProximaDosis.Size = new Size(209, 30);
            dtpProximaDosis.TabIndex = 21;
            // 
            // txtDosis
            // 
            txtDosis.Font = new Font("Century Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDosis.Location = new Point(433, 289);
            txtDosis.Name = "txtDosis";
            txtDosis.Size = new Size(209, 28);
            txtDosis.TabIndex = 22;
            // 
            // txtVeterinario
            // 
            txtVeterinario.Font = new Font("Century Gothic", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtVeterinario.Location = new Point(433, 333);
            txtVeterinario.Name = "txtVeterinario";
            txtVeterinario.Size = new Size(209, 28);
            txtVeterinario.TabIndex = 23;
            // 
            // btnGuardarVacuna
            // 
            btnGuardarVacuna.BackColor = Color.FromArgb(40, 57, 70);
            btnGuardarVacuna.FlatStyle = FlatStyle.Flat;
            btnGuardarVacuna.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardarVacuna.ForeColor = Color.WhiteSmoke;
            btnGuardarVacuna.Location = new Point(208, 394);
            btnGuardarVacuna.Name = "btnGuardarVacuna";
            btnGuardarVacuna.Size = new Size(188, 44);
            btnGuardarVacuna.TabIndex = 24;
            btnGuardarVacuna.Text = "Guardar Vacuna";
            btnGuardarVacuna.UseVisualStyleBackColor = false;
            btnGuardarVacuna.Click += btnGuardarVacuna_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(40, 57, 70);
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = Color.WhiteSmoke;
            btnEliminar.Location = new Point(511, 394);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(131, 44);
            btnEliminar.TabIndex = 25;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnLimpiar_Click;
            // 
            // tablaVacunas
            // 
            tablaVacunas.BackgroundColor = SystemColors.ControlLight;
            tablaVacunas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tablaVacunas.Location = new Point(42, 483);
            tablaVacunas.Name = "tablaVacunas";
            tablaVacunas.RowHeadersWidth = 51;
            tablaVacunas.Size = new Size(600, 276);
            tablaVacunas.TabIndex = 26;
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.FromArgb(40, 57, 70);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVolver.ForeColor = Color.WhiteSmoke;
            btnVolver.Location = new Point(24, 32);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(102, 34);
            btnVolver.TabIndex = 27;
            btnVolver.Text = " Volver";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.vacuna;
            pictureBox1.Location = new Point(14, 122);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(181, 224);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 28;
            pictureBox1.TabStop = false;
            // 
            // FrmRegistrarVacuna
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(688, 777);
            Controls.Add(pictureBox1);
            Controls.Add(btnVolver);
            Controls.Add(tablaVacunas);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardarVacuna);
            Controls.Add(txtVeterinario);
            Controls.Add(txtDosis);
            Controls.Add(dtpProximaDosis);
            Controls.Add(dtpFechaAplicacion);
            Controls.Add(cmbTipoVacuna);
            Controls.Add(txtNombreMascota);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pictureBox4);
            Controls.Add(label1);
            Name = "FrmRegistrarVacuna";
            Text = "FrmRegistrarVacuna";
            Load += FrmRegistrarVacuna_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)tablaVacunas).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private Label label1;
        private PictureBox pictureBox4;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtNombreMascota;
        private ComboBox cmbTipoVacuna;
        private DateTimePicker dtpFechaAplicacion;
        private DateTimePicker dtpProximaDosis;
        private TextBox txtDosis;
        private TextBox txtVeterinario;
        private Button btnGuardarVacuna;
        private Button btnEliminar;
        private DataGridView tablaVacunas;
        private Button btnVolver;
        private PictureBox pictureBox1;
    }
}