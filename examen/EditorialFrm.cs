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
    public partial class EditorialFrm : Form
    {
        int editorial_id = 0;
        public EditorialFrm()
        {
            InitializeComponent();
        }
        public void limpiar()
        {
            txtnombre.Clear();
            txtpais.Clear();
            txtweb.Clear();
            editorial_id = 0;   
            txtnombre.Focus();
        }
        private void EditorialFrm_Load(object sender, EventArgs e)
        {
            dg1.DataSource = Editorial.Obtener();
            if(dg1.ColumnCount>0)
            {
                dg1.Columns["id"].Visible = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = txtnombre.Text;
            string pais = txtpais.Text;
            string sitio_web = txtweb.Text;
            bool resultado = false;
            if (editorial_id == 0)
            {
                resultado = Editorial.guardar(nombre, pais,sitio_web);
            }
            else
            {
                resultado = Editorial.editar(nombre, pais,sitio_web, editorial_id);
            }
            if (resultado)
            {
                MessageBox.Show("Datos guardados correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error al guardar los datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            dg1.DataSource = Editorial.Obtener();
            limpiar();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtnombre.Text = dg1.CurrentRow.Cells["nombre"].Value.ToString();
            txtpais.Text = dg1.CurrentRow.Cells["pais"].Value.ToString();
            txtweb.Text = dg1.CurrentRow.Cells["sitio_web"].Value.ToString();
            editorial_id = Convert.ToInt32(dg1.CurrentRow.Cells["id"].Value);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dg1.CurrentRow.Cells["id"].Value.ToString());
            bool resultado = Editorial.eliminar(id);
            if(resultado)
            {
                MessageBox.Show("Datos eliminados correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error al eliminar los datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            dg1.DataSource = Editorial.Obtener();
            limpiar();
        }
    }
}
