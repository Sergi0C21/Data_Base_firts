namespace Data_Base_firts.Vistas.Principal.Usuarios
{
    partial class frm_agregar_usuario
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txt_roles = new TextBox();
            txt_nombre = new TextBox();
            txt_apellido = new TextBox();
            txt_email = new TextBox();
            txt_contrasenia = new TextBox();
            btn_guardar = new Button();
            btn_cancelar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 27);
            label1.Name = "label1";
            label1.Size = new Size(58, 28);
            label1.TabIndex = 0;
            label1.Text = "Roles";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 99);
            label2.Name = "label2";
            label2.Size = new Size(85, 28);
            label2.TabIndex = 1;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 172);
            label3.Name = "label3";
            label3.Size = new Size(86, 28);
            label3.TabIndex = 2;
            label3.Text = "Apellido";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(228, 27);
            label4.Name = "label4";
            label4.Size = new Size(59, 28);
            label4.TabIndex = 3;
            label4.Text = "Email";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(228, 99);
            label5.Name = "label5";
            label5.Size = new Size(110, 28);
            label5.TabIndex = 4;
            label5.Text = "Contraseña";
            // 
            // txt_roles
            // 
            txt_roles.Location = new Point(26, 58);
            txt_roles.Name = "txt_roles";
            txt_roles.Size = new Size(175, 34);
            txt_roles.TabIndex = 5;
            // 
            // txt_nombre
            // 
            txt_nombre.Location = new Point(26, 130);
            txt_nombre.Name = "txt_nombre";
            txt_nombre.Size = new Size(175, 34);
            txt_nombre.TabIndex = 6;
            // 
            // txt_apellido
            // 
            txt_apellido.Location = new Point(26, 203);
            txt_apellido.Name = "txt_apellido";
            txt_apellido.Size = new Size(175, 34);
            txt_apellido.TabIndex = 7;
            // 
            // txt_email
            // 
            txt_email.Location = new Point(228, 58);
            txt_email.Name = "txt_email";
            txt_email.Size = new Size(175, 34);
            txt_email.TabIndex = 8;
            // 
            // txt_contrasenia
            // 
            txt_contrasenia.Location = new Point(228, 130);
            txt_contrasenia.Name = "txt_contrasenia";
            txt_contrasenia.Size = new Size(175, 34);
            txt_contrasenia.TabIndex = 9;
            // 
            // btn_guardar
            // 
            btn_guardar.Location = new Point(107, 243);
            btn_guardar.Name = "btn_guardar";
            btn_guardar.Size = new Size(94, 35);
            btn_guardar.TabIndex = 10;
            btn_guardar.Text = "Guardar";
            btn_guardar.UseVisualStyleBackColor = true;
            // 
            // btn_cancelar
            // 
            btn_cancelar.Location = new Point(228, 243);
            btn_cancelar.Name = "btn_cancelar";
            btn_cancelar.Size = new Size(94, 35);
            btn_cancelar.TabIndex = 11;
            btn_cancelar.Text = "Cancelar";
            btn_cancelar.UseVisualStyleBackColor = true;
            // 
            // Agregar_usuario
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(426, 293);
            Controls.Add(btn_cancelar);
            Controls.Add(btn_guardar);
            Controls.Add(txt_contrasenia);
            Controls.Add(txt_email);
            Controls.Add(txt_apellido);
            Controls.Add(txt_nombre);
            Controls.Add(txt_roles);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "Agregar_usuario";
            Text = "Agregar_usuario";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txt_roles;
        private TextBox txt_nombre;
        private TextBox txt_apellido;
        private TextBox txt_email;
        private TextBox txt_contrasenia;
        private Button btn_guardar;
        private Button btn_cancelar;
    }
}