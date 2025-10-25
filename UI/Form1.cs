using BLL;
using Entity;

namespace UI
{
    public partial class Form1 : Form
    {
        private EntradaBusiness entradaBusiness = new EntradaBusiness();
        private TipoTurismoBusiness tipoTurismoBusiness = new TipoTurismoBusiness();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAlta_Click(object sender, EventArgs e)
        {
            try
            {
                EntradaEntity entrada = new EntradaEntity();
                entrada.TipoTurismo = new TipoTurismoEntity();
                entrada.TipoTurismo.IdTipoTurismo = Convert.ToInt32(cmbTipoTurismo.SelectedValue);
                entrada.DniPasaporte = txtDNI.Text;
                entrada.Monto = Convert.ToDouble(txtMonto.Text);
                entrada.FechaValidez = dateFechaValidez.Value;
                entradaBusiness.guardarEntrada(entrada);
                actualizarDgv();
                MessageBox.Show("Entrada guardada corectamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void actualizarDgv()
        {
            dgvEntradas.DataSource = null;
            dgvEntradas.DataSource = entradaBusiness.getAll();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            actualizarDgv();
            cmbTipoTurismo.DataSource = null;
            cmbTipoTurismo.DataSource = tipoTurismoBusiness.getAll();
            cmbTipoTurismo.ValueMember = "IdTipoTurismo";
            cmbTipoTurismo.DisplayMember = "Descripcion";
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                entradaBusiness.eliminarEntrada(Convert.ToInt32(txtIdEntradaEliminar.Text));
                MessageBox.Show("Entrada eliminada correctamente");
                actualizarDgv();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                entradaBusiness.extenderVigencia(Convert.ToInt32(txtModificar.Text),dateModificar.Value);
                MessageBox.Show("Entrada modificada correctamente");
                actualizarDgv();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
