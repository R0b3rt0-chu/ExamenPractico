using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using examen.Modelo;

namespace examen
{
    public partial class CategoriaFrm : Form
    {
        int categoria_id = 0;
        public CategoriaFrm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombres = txtnombre.Text;
            bool resultado = false;
            if (categoria_id==0)
            {
                resultado = Categoria.guardar(nombres);
            }
            else
            {
                resultado = Categoria.editar(nombres, categoria_id);
            }
            if (resultado)
            {
                MessageBox.Show("Datos guardados correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error al guardar los datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            dg1.DataSource = Categoria.Obtener();
            limpiar();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            txtnombre.Text = dg1.CurrentRow.Cells["nombre"].Value.ToString();
            categoria_id = Convert.ToInt32(dg1.CurrentRow.Cells["id"].Value);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dg1.CurrentRow.Cells["id"].Value.ToString());
            bool resultado = Categoria.eliminar(id);
            if (resultado)
            {
                MessageBox.Show("Datos eliminados correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error al eliminar los datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            dg1.DataSource = Categoria.Obtener();
            limpiar();
        }

        private void CategoriaFrm_Load(object sender, EventArgs e)
        {
            dg1.DataSource = Categoria.Obtener();
            if(dg1.Rows.Count > 0)
            {
                dg1.Columns["id"].Visible = false;
            }

        }
        public void limpiar()
        {
            txtnombre.Clear();
            categoria_id = 0;
            txtnombre.Focus();
           
        }
    }
}
