namespace Proyecto_Veterinaria
{
    partial class FrmRegistrarMascota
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRegistrarMascota));
            panel1 = new Panel();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            atras = new PictureBox();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            btnEliminar = new Button();
            dtpProximaCita = new DateTimePicker();
            txtEdad = new TextBox();
            label8 = new Label();
            label7 = new Label();
            dgvMascotas = new DataGridView();
            btnRegistrar = new Button();
            txtRaza = new TextBox();
            txtTipoAnimal = new TextBox();
            txtNombreDueno = new TextBox();
            txtNombreMascota = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)atras).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(atras);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(725, 741);
            panel1.TabIndex = 0;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.pet_hotel_document_icon_outline_style_vector_removebg_preview;
            pictureBox2.Location = new Point(579, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(91, 70);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 15;
            pictureBox2.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(40, 57, 70);
            label1.Location = new Point(196, 23);
            label1.Name = "label1";
            label1.Size = new Size(338, 44);
            label1.TabIndex = 2;
            label1.Text = "Registrar Mascota";
            // 
            // atras
            // 
            atras.Cursor = Cursors.Hand;
            atras.Image = (Image)resources.GetObject("atras.Image");
            atras.Location = new Point(3, 9);
            atras.Name = "atras";
            atras.Size = new Size(63, 58);
            atras.SizeMode = PictureBoxSizeMode.StretchImage;
            atras.TabIndex = 3;
            atras.TabStop = false;
            atras.Click += atras_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(40, 55, 70);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(btnEliminar);
            panel2.Controls.Add(dtpProximaCita);
            panel2.Controls.Add(txtEdad);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(dgvMascotas);
            panel2.Controls.Add(btnRegistrar);
            panel2.Controls.Add(txtRaza);
            panel2.Controls.Add(txtTipoAnimal);
            panel2.Controls.Add(txtNombreDueno);
            panel2.Controls.Add(txtNombreMascota);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(23, 95);
            panel2.Name = "panel2";
            panel2.Size = new Size(678, 630);
            panel2.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.mascotas;
            pictureBox1.Location = new Point(10, 24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(142, 196);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 18;
            pictureBox1.TabStop = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.WhiteSmoke;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = Color.FromArgb(40, 57, 70);
            btnEliminar.Location = new Point(370, 231);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(119, 50);
            btnEliminar.TabIndex = 17;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dtpProximaCita
            // 
            dtpProximaCita.CustomFormat = "dd/MM/yyyy hh:mm tt";
            dtpProximaCita.Font = new Font("Century Gothic", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpProximaCita.Format = DateTimePickerFormat.Custom;
            dtpProximaCita.Location = new Point(370, 180);
            dtpProximaCita.Name = "dtpProximaCita";
            dtpProximaCita.Size = new Size(289, 30);
            dtpProximaCita.TabIndex = 16;
            // 
            // txtEdad
            // 
            txtEdad.BorderStyle = BorderStyle.FixedSingle;
            txtEdad.Font = new Font("Century Gothic", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEdad.Location = new Point(370, 147);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(289, 30);
            txtEdad.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(158, 180);
            label8.Name = "label8";
            label8.Size = new Size(157, 23);
            label8.TabIndex = 13;
            label8.Text = "- Próxima cita: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(158, 147);
            label7.Name = "label7";
            label7.Size = new Size(85, 23);
            label7.TabIndex = 12;
            label7.Text = "- Edad: ";
            // 
            // dgvMascotas
            // 
            dgvMascotas.BackgroundColor = Color.WhiteSmoke;
            dgvMascotas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMascotas.Location = new Point(20, 303);
            dgvMascotas.Name = "dgvMascotas";
            dgvMascotas.RowHeadersWidth = 51;
            dgvMascotas.Size = new Size(639, 310);
            dgvMascotas.TabIndex = 11;
            dgvMascotas.CellClick += dgvMascotas_CellClick;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.WhiteSmoke;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.ForeColor = Color.FromArgb(40, 57, 70);
            btnRegistrar.Location = new Point(515, 231);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(144, 50);
            btnRegistrar.TabIndex = 10;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // txtRaza
            // 
            txtRaza.BorderStyle = BorderStyle.FixedSingle;
            txtRaza.Font = new Font("Century Gothic", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRaza.Location = new Point(370, 114);
            txtRaza.Name = "txtRaza";
            txtRaza.Size = new Size(289, 30);
            txtRaza.TabIndex = 9;
            // 
            // txtTipoAnimal
            // 
            txtTipoAnimal.BorderStyle = BorderStyle.FixedSingle;
            txtTipoAnimal.Font = new Font("Century Gothic", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTipoAnimal.Location = new Point(370, 81);
            txtTipoAnimal.Name = "txtTipoAnimal";
            txtTipoAnimal.Size = new Size(289, 30);
            txtTipoAnimal.TabIndex = 8;
            // 
            // txtNombreDueno
            // 
            txtNombreDueno.BorderStyle = BorderStyle.FixedSingle;
            txtNombreDueno.Font = new Font("Century Gothic", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombreDueno.Location = new Point(370, 48);
            txtNombreDueno.Name = "txtNombreDueno";
            txtNombreDueno.Size = new Size(289, 30);
            txtNombreDueno.TabIndex = 7;
            // 
            // txtNombreMascota
            // 
            txtNombreMascota.BorderStyle = BorderStyle.FixedSingle;
            txtNombreMascota.Font = new Font("Century Gothic", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombreMascota.Location = new Point(370, 15);
            txtNombreMascota.Name = "txtNombreMascota";
            txtNombreMascota.Size = new Size(289, 30);
            txtNombreMascota.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(158, 15);
            label6.Name = "label6";
            label6.Size = new Size(207, 23);
            label6.TabIndex = 4;
            label6.Text = "- Nombre mascota: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(158, 48);
            label5.Name = "label5";
            label5.Size = new Size(221, 23);
            label5.TabIndex = 3;
            label5.Text = "- Nombre del dueño: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(158, 81);
            label4.Name = "label4";
            label4.Size = new Size(180, 23);
            label4.TabIndex = 2;
            label4.Text = "- Tipo de animal: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(158, 114);
            label3.Name = "label3";
            label3.Size = new Size(83, 23);
            label3.TabIndex = 1;
            label3.Text = "- Raza: ";
            label3.Click += label3_Click;
            // 
            // FrmRegistrarMascota
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(724, 737);
            Controls.Add(panel1);
            Name = "FrmRegistrarMascota";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registrar Mascota";
            Load += FrmRegistrarMascota_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)atras).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private PictureBox atras;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txtRaza;
        private TextBox txtTipoAnimal;
        private TextBox txtNombreDueno;
        private TextBox txtNombreMascota;
        private Button btnRegistrar;
        private DataGridView dgvMascotas;
        private TextBox txtEdad;
        private Label label8;
        private Label label7;
        private DateTimePicker dtpProximaCita;
        private Button btnEliminar;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
    }
}