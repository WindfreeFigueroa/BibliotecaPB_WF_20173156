using System.Reflection.Emit;

namespace Prestamo_biblioteca
{
    public partial class Form1 : Form
    {

        // Precio de cada día de mora
        const decimal PRECIO_MORA = 25;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {
            // Validar los datos del estudiante y libro
            if (string.IsNullOrWhiteSpace(txtEstudiante.Text) ||
                string.IsNullOrWhiteSpace(txtTitulo.Text) ||
                string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show(
                    "Debe completar los datos del estudiante y del libro.",
                    "Datos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }


            // Registrar fecha del préstamo
            dtpFecha.Value = DateTime.Today;

            // Obtener cantidad de días
            int dias = Convert.ToInt32(nudDias.Value);

            // Calcular fecha límite
            dtpFechaLimite.Value = dtpFecha.Value.AddDays(dias);

            if (txtCodigo.Text.Length != 4)
            {
                MessageBox.Show(
                    "El código debe contener exactamente 4 dígitos.",
                    "Código incorrecto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtCodigo.Focus();
                return;
            }

            // Validar cantidad de días
            if (nudDias.Value < 1 || nudDias.Value > 15)
            {
                MessageBox.Show(
                    "La cantidad de días debe estar entre 1 y 15.",
                    "Cantidad de días incorrecta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                nudDias.Focus();
                return;
            }

            // Mostrar confirmación
            MessageBox.Show(
                "Préstamo registrado correctamente.\n" +
                "Fecha límite: " +
                dtpFechaLimite.Value.ToShortDateString(),
                "Préstamo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {

            // Obtener fechas
            DateTime fechaLimite = dtpFechaLimite.Value.Date;
            DateTime fechaDevolucion = dtpDevolver.Value.Date;

            // Calcular días de mora
            int diasMora = (fechaDevolucion - fechaLimite).Days;

            // Si no existe mora, establecer cero
            if (diasMora < 0)
            {
                diasMora = 0;
            }

            // Calcular total a pagar
            decimal totalMora = diasMora * PRECIO_MORA;

            // Mostrar resultado
            lblRetraso.Text =
                "Días de mora: " + diasMora +
                " | Total a pagar: RD$" +
                totalMora.ToString("N2");

            // Informar resultado
            MessageBox.Show(
                "Devolución procesada.\n\n" +
                "Días de mora: " + diasMora + "\n" +
                "Multa por día: RD$25.00\n" +
                "Total a pagar: RD$" + totalMora.ToString("N2"),
                "Resultado de devolución",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Permitir máximo 4 caracteres
            txtCodigo.MaxLength = 4;

            // Establecer la fecha actual
            dtpFecha.Value = DateTime.Today;

            // Fecha de devolución inicial
            dtpDevolver.Value = DateTime.Today;

            // Configurar cantidad de días
            nudDias.Minimum = 1;
            nudDias.Maximum = 15;
            nudDias.Value = 1;

            lblRetraso.Text = "Total de mora: RD$0.00";
        }

        private void txtCodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solamente números y teclas de control
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
