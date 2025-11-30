namespace _02_CRUD.Vistas
{
    partial class frm_login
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
            txt_correo = new TextBox();
            btn_Login1 = new Button();
            txt_contrasenia = new TextBox();
            label2 = new Label();
            label3 = new Label();
            btn_login2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(45, 12);
            label1.Name = "label1";
            label1.Size = new Size(206, 32);
            label1.TabIndex = 0;
            label1.Text = "INICIO DE SESION";
            // 
            // txt_correo
            // 
            txt_correo.Font = new Font("Segoe UI", 14F);
            txt_correo.Location = new Point(14, 89);
            txt_correo.Margin = new Padding(3, 4, 3, 4);
            txt_correo.Name = "txt_correo";
            txt_correo.Size = new Size(236, 39);
            txt_correo.TabIndex = 1;
            txt_correo.Leave += txt_correo_Leave;
            // 
            // btn_Login1
            // 
            btn_Login1.Font = new Font("Segoe UI", 14F);
            btn_Login1.Location = new Point(14, 224);
            btn_Login1.Margin = new Padding(3, 4, 3, 4);
            btn_Login1.Name = "btn_Login1";
            btn_Login1.Size = new Size(104, 49);
            btn_Login1.TabIndex = 2;
            btn_Login1.Text = "Iniciar Sesión ";
            btn_Login1.UseVisualStyleBackColor = true;
            btn_Login1.Click += btn_Login1_Click;
            // 
            // txt_contrasenia
            // 
            txt_contrasenia.Font = new Font("Segoe UI", 14F);
            txt_contrasenia.Location = new Point(14, 173);
            txt_contrasenia.Margin = new Padding(3, 4, 3, 4);
            txt_contrasenia.Name = "txt_contrasenia";
            txt_contrasenia.Size = new Size(236, 39);
            txt_contrasenia.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(14, 136);
            label2.Name = "label2";
            label2.Size = new Size(134, 32);
            label2.TabIndex = 4;
            label2.Text = "Contraseña";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F);
            label3.Location = new Point(14, 52);
            label3.Name = "label3";
            label3.Size = new Size(210, 32);
            label3.TabIndex = 5;
            label3.Text = "Correo Electrónico";
            // 
            // btn_login2
            // 
            btn_login2.Font = new Font("Segoe UI", 14F);
            btn_login2.Location = new Point(127, 224);
            btn_login2.Margin = new Padding(3, 4, 3, 4);
            btn_login2.Name = "btn_login2";
            btn_login2.Size = new Size(104, 49);
            btn_login2.TabIndex = 6;
            btn_login2.Text = "Cancelar";
            btn_login2.UseVisualStyleBackColor = true;
            btn_login2.Click += btn_login2_Click;
            // 
            // frm_login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(264, 305);
            Controls.Add(btn_login2);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txt_contrasenia);
            Controls.Add(btn_Login1);
            Controls.Add(txt_correo);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frm_login";
            Text = "Inicio de Sesion";
            Load += frm_login_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txt_correo;
        private Button btn_Login1;
        private TextBox txt_contrasenia;
        private Label label2;
        private Label label3;
        private Button btn_login2;
    }
}