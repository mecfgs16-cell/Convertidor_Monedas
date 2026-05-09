using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace ConversorMonedas
{
    public partial class Form2 : Form
    {
        // Propiedad para devolver las monedas seleccionadas al form1
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<string> MonedasSeleccionadas { get; set; } = new List<string>(); //Lista para almacenar las monedas seleccionadas concepto anteriormente

        public Form2(string monedaOrigen)
        {
            InitializeComponent();

            // Lista
            string[] todas = {
                "MXN - Peso mexicano",
                "USD - Dolar estadounidense",
                "CAD - Dolar canadiense",
                "EUR - Euro",
                "JPY - Yen japones"
            };

            // clbDestino es el nombre de tu CheckedListBox en el diseño
            clbDestino.Items.Clear();

            // Solo agregar las que no sean la moneda de origen
            foreach (var m in todas)
            {
                if (!m.StartsWith(monedaOrigen))
                {
                    clbDestino.Items.Add(m);
                }
            }
        }
        //evento p[ara el boton aceptar,guarda las monedas seleccionadas
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            MonedasSeleccionadas.Clear();
            // Guarda las monedas seleccionadas
            foreach (var item in clbDestino.CheckedItems)
            {
                MonedasSeleccionadas.Add(item.ToString());
            }
            // Cerrar con OK para indicar que se seleccionaron monedas
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        //evento para el boton cancelar, simplemente cierra la ventana sin guardar nada
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}