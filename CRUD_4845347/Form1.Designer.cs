namespace CRUD_4845347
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
            label3 = new Label();
            label4 = new Label();
            txtBase = new TextBox();
            txtPerimetro = new TextBox();
            txtAltura = new TextBox();
            txtSuperficie = new TextBox();
            label5 = new Label();
            btnCalcular = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            btnEliminar = new Button();
            btnModificar = new Button();
            btnConsultar = new Button();
            btnGuardar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 124);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 0;
            label1.Text = "Base";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 242);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 1;
            label2.Text = "Superficie";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(39, 205);
            label3.Name = "label3";
            label3.Size = new Size(59, 15);
            label3.TabIndex = 2;
            label3.Text = "Perimetro";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(39, 164);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 3;
            label4.Text = "Altura";
            // 
            // txtBase
            // 
            txtBase.Location = new Point(116, 116);
            txtBase.Name = "txtBase";
            txtBase.Size = new Size(100, 23);
            txtBase.TabIndex = 4;
            // 
            // txtPerimetro
            // 
            txtPerimetro.Location = new Point(116, 197);
            txtPerimetro.Name = "txtPerimetro";
            txtPerimetro.Size = new Size(100, 23);
            txtPerimetro.TabIndex = 5;
            // 
            // txtAltura
            // 
            txtAltura.Location = new Point(116, 156);
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(100, 23);
            txtAltura.TabIndex = 6;
            // 
            // txtSuperficie
            // 
            txtSuperficie.Location = new Point(116, 234);
            txtSuperficie.Name = "txtSuperficie";
            txtSuperficie.Size = new Size(100, 23);
            txtSuperficie.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(99, 44);
            label5.Name = "label5";
            label5.Size = new Size(228, 27);
            label5.TabIndex = 8;
            label5.Text = "Perimetro y Superficie";
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = Color.RosyBrown;
            btnCalcular.Location = new Point(288, 102);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(75, 23);
            btnCalcular.TabIndex = 9;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.RosyBrown;
            btnLimpiar.Location = new Point(288, 142);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 10;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.RosyBrown;
            btnSalir.Location = new Point(348, 415);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 11;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.RosyBrown;
            btnEliminar.Location = new Point(99, 329);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.RosyBrown;
            btnModificar.Location = new Point(288, 222);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(75, 23);
            btnModificar.TabIndex = 13;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = Color.RosyBrown;
            btnConsultar.Location = new Point(288, 183);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(75, 23);
            btnConsultar.TabIndex = 14;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.RosyBrown;
            btnGuardar.Location = new Point(267, 329);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 15;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(435, 450);
            Controls.Add(btnGuardar);
            Controls.Add(btnConsultar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnCalcular);
            Controls.Add(label5);
            Controls.Add(txtSuperficie);
            Controls.Add(txtAltura);
            Controls.Add(txtPerimetro);
            Controls.Add(txtBase);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtBase;
        private TextBox txtPerimetro;
        private TextBox txtAltura;
        private TextBox txtSuperficie;
        private Label label5;
        private Button btnCalcular;
        private Button btnLimpiar;
        private Button btnSalir;
        private Button btnEliminar;
        private Button btnModificar;
        private Button btnConsultar;
        private Button btnGuardar;
    }
}
