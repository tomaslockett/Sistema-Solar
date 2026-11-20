using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace View
{
    public partial class Form1 : Form
    {
        public BLLCuerpoCeleste BLLCUERPO = new BLLCuerpoCeleste();
        public BLLTipo BLLTIPO = new BLLTipo();
        public Form1()
        {
            InitializeComponent();
            Refrescar();
        }

        private void buttonAlta_Click(object sender, EventArgs e)
        {
            try
            {
                ValidarTexto(textBoxNombre.Text);
                if (comboBoxTipo.SelectedItem == null)
                {
                    throw new Exception("Debe seleccionar un tipo de cuerpo celeste.");
                }
                CuerpoCeleste cuerpo = new CuerpoCeleste();
                cuerpo.Nombre = textBoxNombre.Text;
                cuerpo.TipoCuerpo = (TipoCuerpo)comboBoxTipo.SelectedItem;
                BLLCUERPO.Agregar(cuerpo);
                Refrescar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonBaja_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewCuerpoCeleste.CurrentRow == null)
                {
                    throw new Exception("Debe seleccionar un cuerpo celeste para modificar.");
                }
                CuerpoCeleste cuerpo = (CuerpoCeleste)dataGridViewCuerpoCeleste.CurrentRow.DataBoundItem;
                BLLCUERPO.Baja(cuerpo);
                Refrescar();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewCuerpoCeleste.CurrentRow == null)
                {
                    throw new Exception("Debe seleccionar un cuerpo celeste para modificar.");
                }
                if (comboBoxTipo.SelectedItem == null)
                {
                    throw new Exception("Debe seleccionar un tipo de cuerpo celeste.");
                }
                CuerpoCeleste cuerpo = (CuerpoCeleste)dataGridViewCuerpoCeleste.CurrentRow.DataBoundItem;
                cuerpo.Nombre = textBoxNombre.Text;
                cuerpo.TipoCuerpo = (TipoCuerpo)comboBoxTipo.SelectedItem;
                BLLCUERPO.Modificar(cuerpo);
                Refrescar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                BLLCUERPO.Asignarsatelite((CuerpoCeleste)comboBoxCuerpo.SelectedItem, (CuerpoCeleste)comboBoxSatelite.SelectedItem);
                Refrescar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonQuitar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewSatelites.CurrentRow == null || dataGridViewCuerpoCeleste.CurrentRow == null)
                {
                    throw new Exception("Debe seleccionar un satelite para quitar.");
                }
                CuerpoCeleste cuerpo = (CuerpoCeleste)dataGridViewCuerpoCeleste.CurrentRow.DataBoundItem;
                CuerpoCeleste satelite = (CuerpoCeleste)dataGridViewSatelites.CurrentRow.DataBoundItem;
                BLLCUERPO.QuitarSatelite(cuerpo, satelite);
                Refrescar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Refrescar();
        }

        public void Refrescar()
        {
            var ListaCuerposCeleste = BLLCUERPO.Listar();
            var Tipos = BLLTIPO.Listar();

            CargarGrilla(dataGridViewCuerpoCeleste, ListaCuerposCeleste);
            CargarGrilla(dataGridViewSatelites, null);

            CargarCombo(comboBoxTipo, Tipos);
            CargarCombo(comboBoxSatelite, BLLCUERPO.ListarSatelite());
            CargarCombo(comboBoxCuerpo, new List<CuerpoCeleste>(ListaCuerposCeleste));

            textBoxNombre.Clear();

            RefrescarSatelites();
        }

        public void RefrescarSatelites()
        {
            if (dataGridViewCuerpoCeleste.CurrentRow == null)
            {
                return;
            }
            CuerpoCeleste Sel = (CuerpoCeleste)dataGridViewCuerpoCeleste.CurrentRow.DataBoundItem;
            CargarGrilla(dataGridViewSatelites, Sel.TipoCuerpo.Nombre == "Planeta" ? Sel.Satelites : null);
        }

        public void CargarGrilla(DataGridView data, object datos)
        {
            data.DataSource = null;
            data.DataSource = datos;
        }

        public void CargarCombo(ComboBox combo, object datos)
        {
            combo.DataSource = null;
            combo.DataSource = datos;
            combo.DisplayMember = "Nombre";
            combo.ValueMember = "Id";
        }

        public void ValidarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                throw new Exception("El campo no puede estar vacío.");
            }
        }

        private void dataGridViewCuerpoCeleste_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            CuerpoCeleste cuerpo = (CuerpoCeleste)dataGridViewCuerpoCeleste.Rows[e.RowIndex].DataBoundItem;
            textBoxNombre.Text = cuerpo.Nombre;
            comboBoxTipo.SelectedValue = cuerpo.TipoCuerpo.Id;
            CargarGrilla(dataGridViewSatelites, cuerpo.TipoCuerpo.Nombre == "Planeta" ? cuerpo.Satelites : null);
        }
    }
}
