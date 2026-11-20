using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace View
{
    public partial class Form1 : Form
    {
        private BLLCuerpoCeleste BLLCUERPO = new BLLCuerpoCeleste();
        private BLLTipoCuerpo BLLTIPO = new BLLTipoCuerpo();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                Refrescar();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void Refrescar()
        {
            var activos = BLLCUERPO.ListarActivos();
            var tipos = BLLTIPO.ListarTipos();

            CargarGrilla(dataGridViewCuerpo, activos);
            CargarGrilla(dataGridViewTipos, tipos);
            CargarGrilla(dataGridViewCuerpoSatelite, null);

            CargarCombo(comboBoxTipo, tipos);
            CargarCombo(comboBoxCuerpo, new List<CuerpoCeleste>(activos));
            CargarCombo(comboBoxSatelite, BLLCUERPO.ListarSatelites());

            textBoxNombre.Clear();
            textBoxTipoNombre.Clear();
            refrescarSatelites();
        }

        private void CargarGrilla(DataGridView dgv, object datos)
        {
            dgv.DataSource = null;
            dgv.DataSource = datos;
        }

        private void CargarCombo(ComboBox cmb, object datos)
        {
            cmb.DataSource = null;
            cmb.DataSource = datos;
            cmb.DisplayMember = "Nombre";
            cmb.ValueMember = "Id";
        }

        private void ValidarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) { throw new Exception("El nombre es obligatorio"); }
               
        }


        private void buttonAlta_Click(object sender, EventArgs e)
        {
            try
            {
                ValidarTexto(textBoxNombre.Text);
                if (comboBoxTipo.SelectedItem == null) { throw new Exception("Seleccione un tipo."); }

                CuerpoCeleste Nuevo = new CuerpoCeleste();
                Nuevo.Nombre = textBoxNombre.Text.Trim();
                Nuevo.TipoCuerpo = (TipoCuerpo)comboBoxTipo.SelectedItem;

                BLLCUERPO.Alta(Nuevo);
                Refrescar();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void buttonModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewCuerpo.CurrentRow == null){throw new Exception("Seleccione una fila.");}
                ValidarTexto(textBoxNombre.Text);
                if (comboBoxTipo.SelectedItem == null){throw new Exception("Seleccione un tipo.");}

                CuerpoCeleste SEL = (CuerpoCeleste)dataGridViewCuerpo.CurrentRow.DataBoundItem;
                SEL.Nombre = textBoxNombre.Text.Trim();
                SEL.TipoCuerpo = (TipoCuerpo)comboBoxTipo.SelectedItem;

                BLLCUERPO.Modificar(SEL);
                Refrescar();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void buttonBaja_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewCuerpo.CurrentRow == null){throw new Exception("Seleccione una fila.");}

                CuerpoCeleste SEL = (CuerpoCeleste)dataGridViewCuerpo.CurrentRow.DataBoundItem;
                BLLCUERPO.Baja(SEL);
                Refrescar();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }


        private void buttonAltaTipo_Click(object sender, EventArgs e)
        {
            try
            {
                ValidarTexto(textBoxTipoNombre.Text);

                TipoCuerpo nuevo = new TipoCuerpo();
                nuevo.Nombre = textBoxTipoNombre.Text.Trim();

                BLLTIPO.Alta(nuevo);
                Refrescar();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void buttonModificarTipo_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewTipos.CurrentRow == null){throw new Exception("Seleccione un tipo");}
                ValidarTexto(textBoxTipoNombre.Text);

                TipoCuerpo sel = (TipoCuerpo)dataGridViewTipos.CurrentRow.DataBoundItem;
                sel.Nombre = textBoxTipoNombre.Text.Trim();

                BLLTIPO.Modificar(sel);
                Refrescar();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void buttonBajaTipo_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewTipos.CurrentRow == null) {throw new Exception("Seleccione un tipo");}

                TipoCuerpo sel = (TipoCuerpo)dataGridViewTipos.CurrentRow.DataBoundItem;
                BLLTIPO.Baja(sel.Id);
                Refrescar();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }


        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                BLLCUERPO.AsignarSatelite((CuerpoCeleste)comboBoxCuerpo.SelectedItem, (CuerpoCeleste)comboBoxSatelite.SelectedItem);
                Refrescar();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void buttonQuitar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewCuerpo.CurrentRow == null || dataGridViewCuerpoSatelite.CurrentRow == null) {throw new Exception("Seleccione planeta y satélite.");}

                CuerpoCeleste planeta = (CuerpoCeleste)dataGridViewCuerpo.CurrentRow.DataBoundItem;
                CuerpoCeleste satelite = (CuerpoCeleste)dataGridViewCuerpoSatelite.CurrentRow.DataBoundItem;

                BLLCUERPO.QuitarSatelite(planeta, satelite);
                Refrescar();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        public void refrescarSatelites()
        {
            if (dataGridViewCuerpo.CurrentRow == null) return;
            CuerpoCeleste sel = (CuerpoCeleste)dataGridViewCuerpo.CurrentRow.DataBoundItem;
            CargarGrilla(dataGridViewCuerpoSatelite, sel.TipoCuerpo.Nombre == "Planeta" ? sel.Satelites : null);
        }

        private void dataGridViewCuerpo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            CuerpoCeleste sel = (CuerpoCeleste)dataGridViewCuerpo.Rows[e.RowIndex].DataBoundItem;
            textBoxNombre.Text = sel.Nombre;
            comboBoxTipo.SelectedValue = sel.TipoCuerpo.Id;

            CargarGrilla(dataGridViewCuerpoSatelite, sel.TipoCuerpo.Nombre == "Planeta" ? sel.Satelites : null);
        }
    }
}
