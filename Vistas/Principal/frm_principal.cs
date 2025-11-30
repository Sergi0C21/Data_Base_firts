using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Data_Base_firts.Vistas.Principal
{
    using Data_Base_firts.Vistas.Clientes;
    using Data_Base_firts.Vistas.Principal.Usuarios;
    public partial class frm_principal : Form
    {
        public frm_principal()
        {
            InitializeComponent();
        }

        private void agregarUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_agregar_usuario agregar_Usuario= new frm_agregar_usuario();
            agregar_Usuario.Show();
        }

        private void agregarClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_agregar_clientes agregarClienteForm = new frm_agregar_clientes();
            agregarClienteForm.Show();
        }
    }
}
