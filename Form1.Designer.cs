namespace Prestamo_biblioteca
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
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            lblRetraso = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtEstudiante = new TextBox();
            txtTitulo = new TextBox();
            dtpFecha = new DateTimePicker();
            txtCodigo = new TextBox();
            nudDias = new NumericUpDown();
            btnPrestar = new Button();
            btnDevolver = new Button();
            btnSalir = new Button();
            dtpDevolver = new DateTimePicker();
            label3 = new Label();
            dtpFechaLimite = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)nudDias).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(31, 27);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 0;
            label1.Text = "Estudiante";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(31, 62);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 1;
            label2.Text = "Titulo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(31, 145);
            label4.Name = "label4";
            label4.Size = new Size(78, 15);
            label4.TabIndex = 3;
            label4.Text = "Devuelto el: ";
            // 
            // lblRetraso
            // 
            lblRetraso.AutoSize = true;
            lblRetraso.Font = new Font("Segoe UI Symbol", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRetraso.Location = new Point(232, 224);
            lblRetraso.Name = "lblRetraso";
            lblRetraso.Size = new Size(69, 25);
            lblRetraso.TabIndex = 4;
            lblRetraso.Text = "label5";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(428, 27);
            label6.Name = "label6";
            label6.Size = new Size(51, 15);
            label6.TabIndex = 5;
            label6.Text = "Codigo: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(428, 60);
            label7.Name = "label7";
            label7.Size = new Size(45, 15);
            label7.TabIndex = 6;
            label7.Text = "Fecha: ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(428, 91);
            label8.Name = "label8";
            label8.Size = new Size(36, 15);
            label8.TabIndex = 7;
            label8.Text = "Dias: ";
            // 
            // txtEstudiante
            // 
            txtEstudiante.BackColor = SystemColors.Info;
            txtEstudiante.Location = new Point(99, 24);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(232, 23);
            txtEstudiante.TabIndex = 8;
            // 
            // txtTitulo
            // 
            txtTitulo.BackColor = SystemColors.Info;
            txtTitulo.Location = new Point(99, 57);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(232, 23);
            txtTitulo.TabIndex = 9;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(486, 54);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(218, 23);
            dtpFecha.TabIndex = 10;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(486, 24);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(76, 23);
            txtCodigo.TabIndex = 11;
            txtCodigo.KeyPress += txtCodigo_KeyPress;
            // 
            // nudDias
            // 
            nudDias.BackColor = Color.WhiteSmoke;
            nudDias.Location = new Point(486, 83);
            nudDias.Name = "nudDias";
            nudDias.Size = new Size(63, 23);
            nudDias.TabIndex = 12;
            // 
            // btnPrestar
            // 
            btnPrestar.Location = new Point(12, 228);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(91, 31);
            btnPrestar.TabIndex = 13;
            btnPrestar.Text = "Prestar";
            btnPrestar.UseVisualStyleBackColor = true;
            btnPrestar.Click += btnPrestar_Click;
            // 
            // btnDevolver
            // 
            btnDevolver.Location = new Point(114, 228);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(85, 31);
            btnDevolver.TabIndex = 14;
            btnDevolver.Text = "Devolver";
            btnDevolver.UseVisualStyleBackColor = true;
            btnDevolver.Click += btnDevolver_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(611, 228);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(84, 31);
            btnSalir.TabIndex = 15;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // dtpDevolver
            // 
            dtpDevolver.Location = new Point(109, 139);
            dtpDevolver.Name = "dtpDevolver";
            dtpDevolver.Size = new Size(222, 23);
            dtpDevolver.TabIndex = 16;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(31, 106);
            label3.Name = "label3";
            label3.Size = new Size(80, 15);
            label3.TabIndex = 17;
            label3.Text = "Fecha Limite:";
            // 
            // dtpFechaLimite
            // 
            dtpFechaLimite.CalendarFont = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpFechaLimite.Location = new Point(114, 100);
            dtpFechaLimite.Name = "dtpFechaLimite";
            dtpFechaLimite.Size = new Size(217, 23);
            dtpFechaLimite.TabIndex = 18;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Honeydew;
            ClientSize = new Size(724, 281);
            Controls.Add(dtpFechaLimite);
            Controls.Add(label3);
            Controls.Add(dtpDevolver);
            Controls.Add(btnSalir);
            Controls.Add(btnDevolver);
            Controls.Add(btnPrestar);
            Controls.Add(nudDias);
            Controls.Add(txtCodigo);
            Controls.Add(dtpFecha);
            Controls.Add(txtTitulo);
            Controls.Add(txtEstudiante);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(lblRetraso);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)nudDias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label4;
        private Label lblRetraso;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtEstudiante;
        private TextBox txtTitulo;
        private DateTimePicker dtpFecha;
        private TextBox txtCodigo;
        private NumericUpDown nudDias;
        private Button btnPrestar;
        private Button btnDevolver;
        private Button btnSalir;
        private DateTimePicker dtpDevolver;
        private Label label3;
        private DateTimePicker dtpFechaLimite;
    }
}
