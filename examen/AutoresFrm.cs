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
    public partial class AutoresFrm : Form
    {
        int Autores_id=0;
        public AutoresFrm()
        {
            InitializeComponent();
        }
        public void limpiar()
        {
          txtNombres.Clear();
            txtApellidos.Clear();
            txtFechaN.Clear();
            txtPais.Clear();
            txtBio.Clear();
            Autores_id = 0;
            txtNombres.Focus();

        }

        private void AutoresFrm_Load(object sender, EventArgs e)
        {
            dg1.DataSource = Autores.Obtener();
            if(dg1.ColumnCount > 0)
            {
                dg1.Columns[0].Visible = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombres = txtNombres.Text;
            string apellidos = txtApellidos.Text;
            string fecha_nacimiento = txtFechaN.Text; 
            string pais = txtPais.Text;
            string biografia = txtBio.Text;
            bool resultado = false;
            if (Autores_id == 0)
            {
                resultado = Autores.guardar(nombres, apellidos, fecha_nacimiento, pais, biografia);
            }
            else
            {
                resultado =Autores.editar(nombres, apellidos, fecha_nacimiento, pais, biografia, Autores_id);
            }
            if (resultado)
            {
                MessageBox.Show("Datos guardados correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error al guardar los datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            dg1.DataSource = Autores.Obtener();
            limpiar();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtNombres.Text = dg1.CurrentRow.Cells["nombres"].Value.ToString();
            txtApellidos.Text = dg1.CurrentRow.Cells["apellidos"].Value.ToString();
            txtFechaN.Text= dg1.CurrentRow.Cells["fecha_nacimiento"].Value.ToString();
            txtPais.Text = dg1.CurrentRow.Cells["pais"].Value.ToString();
            txtBio.Text = dg1.CurrentRow.Cells["biografia"].Value.ToString();
            Autores_id = Convert.ToInt32(dg1.CurrentRow.Cells["id"].Value.ToString());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id=Convert.ToInt32(dg1.CurrentRow.Cells["id"].Value.ToString());
            bool resultado = Autores.eliminar(id);
            if( resultado)
            {
                MessageBox.Show("Datos eliminados correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
           {
                MessageBox.Show("Error al eliminar los datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            dg1.DataSource = Autores.Obtener();
            limpiar();
        }
    }
}
