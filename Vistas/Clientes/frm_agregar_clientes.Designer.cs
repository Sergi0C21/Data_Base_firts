namespace Data_Base_firts.Vistas.Clientes
{
    partial class frm_agregar_clientes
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
            btn_cancelar = new Button();
            btn_guardar = new Button();
            txt_direccion = new TextBox();
            txt_email = new TextBox();
            txt_apellido = new TextBox();
            txt_nombre = new TextBox();
            txt_telefono = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // btn_cancelar
            // 
            btn_cancelar.Location = new Point(215, 248);
            btn_cancelar.Name = "btn_cancelar";
            btn_cancelar.Size = new Size(94, 35);
            btn_cancelar.TabIndex = 23;
            btn_cancelar.Text = "Cancelar";
            btn_cancelar.UseVisualStyleBackColor = true;
            // 
            // btn_guardar
            // 
            btn_guardar.Location = new Point(94, 248);
            btn_guardar.Name = "btn_guardar";
            btn_guardar.Size = new Size(94, 35);
            btn_guardar.TabIndex = 22;
            btn_guardar.Text = "Guardar";
            btn_guardar.UseVisualStyleBackColor = true;
            // 
            // txt_direccion
            // 
            txt_direccion.Location = new Point(215, 135);
            txt_direccion.Name = "txt_direccion";
            txt_direccion.Size = new Size(175, 34);
            txt_direccion.TabIndex = 21;
            // 
            // txt_email
            // 
            txt_email.Location = new Point(215, 63);
            txt_email.Name = "txt_email";
            txt_email.Size = new Size(175, 34);
            txt_email.TabIndex = 20;
            // 
            // txt_apellido
            // 
            txt_apellido.Location = new Point(13, 208);
            txt_apellido.Name = "txt_apellido";
            txt_apellido.Size = new Size(175, 34);
            txt_apellido.TabIndex = 19;
            // 
            // txt_nombre
            // 
            txt_nombre.Location = new Point(13, 135);
            txt_nombre.Name = "txt_nombre";
            txt_nombre.Size = new Size(175, 34);
            txt_nombre.TabIndex = 18;
            // 
            // txt_telefono
            // 
            txt_telefono.Location = new Point(13, 63);
            txt_telefono.Name = "txt_telefono";
            txt_telefono.Size = new Size(175, 34);
            txt_telefono.TabIndex = 17;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(215, 104);
            label5.Name = "label5";
            label5.Size = new Size(94, 28);
            label5.TabIndex = 16;
            label5.Text = "Dirección";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(215, 32);
            label4.Name = "label4";
            label4.Size = new Size(59, 28);
            label4.TabIndex = 15;
            label4.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 177);
            label3.Name = "label3";
            label3.Size = new Size(86, 28);
            label3.TabIndex = 14;
            label3.Text = "Apellido";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 104);
            label2.Name = "label2";
            label2.Size = new Size(85, 28);
            label2.TabIndex = 13;
            label2.Text = "Nombre";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 32);
            label1.Name = "label1";
            label1.Size = new Size(86, 28);
            label1.TabIndex = 12;
            label1.Text = "Teléfono";
            // 
            // frm_agregar_clientes
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(412, 305);
            Controls.Add(btn_cancelar);
            Controls.Add(btn_guardar);
            Controls.Add(txt_direccion);
            Controls.Add(txt_email);
            Controls.Add(txt_apellido);
            Controls.Add(txt_nombre);
            Controls.Add(txt_telefono);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4, 4, 4, 4);
            Name = "frm_agregar_clientes";
            Text = "frm_agregar_clientes";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_cancelar;
        private Button btn_guardar;
        private TextBox txt_direccion;
        private TextBox txt_email;
        private TextBox txt_apellido;
        private TextBox txt_nombre;
        private TextBox txt_telefono;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}