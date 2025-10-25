namespace UI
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
            txtDNI = new TextBox();
            cmbTipoTurismo = new ComboBox();
            txtMonto = new TextBox();
            dateFechaValidez = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnAlta = new Button();
            label5 = new Label();
            dgvEntradas = new DataGridView();
            txtIdEntradaEliminar = new TextBox();
            label6 = new Label();
            label7 = new Label();
            btnEliminar = new Button();
            label8 = new Label();
            label9 = new Label();
            txtModificar = new TextBox();
            dateModificar = new DateTimePicker();
            btnModificar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEntradas).BeginInit();
            SuspendLayout();
            // 
            // txtDNI
            // 
            txtDNI.Location = new Point(24, 167);
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(293, 27);
            txtDNI.TabIndex = 0;
            // 
            // cmbTipoTurismo
            // 
            cmbTipoTurismo.FormattingEnabled = true;
            cmbTipoTurismo.Location = new Point(23, 99);
            cmbTipoTurismo.Name = "cmbTipoTurismo";
            cmbTipoTurismo.Size = new Size(294, 28);
            cmbTipoTurismo.TabIndex = 1;
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(23, 225);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(294, 27);
            txtMonto.TabIndex = 2;
            // 
            // dateFechaValidez
            // 
            dateFechaValidez.Location = new Point(24, 290);
            dateFechaValidez.Name = "dateFechaValidez";
            dateFechaValidez.Size = new Size(293, 27);
            dateFechaValidez.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 76);
            label1.Name = "label1";
            label1.Size = new Size(93, 20);
            label1.TabIndex = 4;
            label1.Text = "Tipo turismo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 144);
            label2.Name = "label2";
            label2.Size = new Size(114, 20);
            label2.TabIndex = 5;
            label2.Text = "DNI / Pasaporte";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 202);
            label3.Name = "label3";
            label3.Size = new Size(53, 20);
            label3.TabIndex = 6;
            label3.Text = "Monto";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(24, 267);
            label4.Name = "label4";
            label4.Size = new Size(99, 20);
            label4.TabIndex = 7;
            label4.Text = "Fecha Validez";
            // 
            // btnAlta
            // 
            btnAlta.Location = new Point(173, 345);
            btnAlta.Name = "btnAlta";
            btnAlta.Size = new Size(144, 29);
            btnAlta.TabIndex = 8;
            btnAlta.Text = "Alta Entrada";
            btnAlta.UseVisualStyleBackColor = true;
            btnAlta.Click += btnAlta_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(23, 9);
            label5.Name = "label5";
            label5.Size = new Size(197, 38);
            label5.TabIndex = 9;
            label5.Text = "Nueva Entrada";
            // 
            // dgvEntradas
            // 
            dgvEntradas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEntradas.Location = new Point(361, 12);
            dgvEntradas.Name = "dgvEntradas";
            dgvEntradas.RowHeadersWidth = 51;
            dgvEntradas.Size = new Size(612, 362);
            dgvEntradas.TabIndex = 10;
            // 
            // txtIdEntradaEliminar
            // 
            txtIdEntradaEliminar.Location = new Point(361, 486);
            txtIdEntradaEliminar.Name = "txtIdEntradaEliminar";
            txtIdEntradaEliminar.Size = new Size(224, 27);
            txtIdEntradaEliminar.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(361, 414);
            label6.Name = "label6";
            label6.Size = new Size(217, 38);
            label6.TabIndex = 12;
            label6.Text = "Eliminar Entrada";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(361, 469);
            label7.Name = "label7";
            label7.Size = new Size(79, 20);
            label7.TabIndex = 13;
            label7.Text = "ID Entrada";
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(441, 528);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(144, 39);
            btnEliminar.TabIndex = 14;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(678, 414);
            label8.Name = "label8";
            label8.Size = new Size(238, 38);
            label8.TabIndex = 15;
            label8.Text = "Extender Vigencia";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(678, 469);
            label9.Name = "label9";
            label9.Size = new Size(79, 20);
            label9.TabIndex = 17;
            label9.Text = "ID Entrada";
            // 
            // txtModificar
            // 
            txtModificar.Location = new Point(678, 486);
            txtModificar.Name = "txtModificar";
            txtModificar.Size = new Size(293, 27);
            txtModificar.TabIndex = 16;
            // 
            // dateModificar
            // 
            dateModificar.Location = new Point(678, 519);
            dateModificar.Name = "dateModificar";
            dateModificar.Size = new Size(293, 27);
            dateModificar.TabIndex = 18;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(827, 552);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(144, 39);
            btnModificar.TabIndex = 19;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(985, 600);
            Controls.Add(btnModificar);
            Controls.Add(dateModificar);
            Controls.Add(label9);
            Controls.Add(txtModificar);
            Controls.Add(label8);
            Controls.Add(btnEliminar);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtIdEntradaEliminar);
            Controls.Add(dgvEntradas);
            Controls.Add(label5);
            Controls.Add(btnAlta);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dateFechaValidez);
            Controls.Add(txtMonto);
            Controls.Add(cmbTipoTurismo);
            Controls.Add(txtDNI);
            Name = "Form1";
            Text = "Modelo Parcial";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEntradas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDNI;
        private ComboBox cmbTipoTurismo;
        private TextBox txtMonto;
        private DateTimePicker dateFechaValidez;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnAlta;
        private Label label5;
        private DataGridView dgvEntradas;
        private TextBox txtIdEntradaEliminar;
        private Label label6;
        private Label label7;
        private Button btnEliminar;
        private Label label8;
        private Label label9;
        private TextBox txtModificar;
        private DateTimePicker dateModificar;
        private Button btnModificar;
    }
}
