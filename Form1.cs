namespace ConversorMonedas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Metodo de las conversiones de monedas en base a l tabla
        private double CalcularConversion(string de, string a, double cant)
        {
            switch (de)
            {
                case "USD":
                    if (a == "MXN") return cant * 17.38;
                    if (a == "CAD") return cant * 1.36;
                    if (a == "EUR") return cant * 0.86;
                    if (a == "JPY") return cant * 157.92;
                    break;
                case "MXN":
                    if (a == "USD") return cant * 0.06;
                    if (a == "CAD") return cant * 0.08;
                    if (a == "EUR") return cant * 0.05;
                    if (a == "JPY") return cant * 9.09;
                    break;
                case "CAD":
                    if (a == "USD") return cant * 0.73;
                    if (a == "MXN") return cant * 12.76;
                    if (a == "EUR") return cant * 0.63;
                    if (a == "JPY") return cant * 115.88;
                    break;
                case "EUR":
                    if (a == "USD") return cant * 1.17;
                    if (a == "MXN") return cant * 20.32;
                    if (a == "CAD") return cant * 1.59;
                    if (a == "JPY") return cant * 184.66;
                    break;
                case "JPY":
                    if (a == "USD") return cant * 0.0063;
                    if (a == "MXN") return cant * 0.1101;
                    if (a == "CAD") return cant * 0.0086;
                    if (a == "EUR") return cant * 0.0054;
                    break;
            }
            return 0;
        }
        //metodo para el simbolo de peso
        private string ObtenerSimbolo(string moneda)
        {
            if (moneda == "EUR") return "€";
            if (moneda == "JPY") return "¥";
            return "$";
        }
        //Evento del boton calcular para abrir la ventana de escoger los tipos de monedas
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // 1. Validaciones basicas
            if (cmbOrigen.SelectedItem == null)
            {
                MessageBox.Show("Seleccione una moneda de origen.");
                return;
            }
            // Validar que el monto sea un numero valido
            if (!double.TryParse(txtMonto.Text, out double monto))
            {
                MessageBox.Show("Ingrese un monto valido.");
                return;
            }

            // 2. Limpiar la seccion de conversiones 
            grpConversiones.Controls.Clear();

            // 3. Abrir ventana de seleccion (Nuevo concepto substring para obtener el codigo de moneda)
            string monedaOrigen = cmbOrigen.SelectedItem.ToString().Substring(0, 3);
            Form2 ventanaSeleccion = new Form2(monedaOrigen); // Pasar la moneda de origen para que no se muestre en la lista de destinos

            if (ventanaSeleccion.ShowDialog() == DialogResult.OK)
            {
                int yOffset = 30; //yOffset para colocar los controles dinamicos de manera ordenada(Algo nuevo que no se muy bien como funciona)

                foreach (string monedaDestinoStr in ventanaSeleccion.MonedasSeleccionadas)// for each para recorrer las monedas seleccionadas en la ventana de seleccion y realizar la conversion correspondiente
                {
                    string codigoDestino = monedaDestinoStr.Substring(0, 3);
                    double resultado = CalcularConversion(monedaOrigen, codigoDestino, monto);
                    string simbolo = ObtenerSimbolo(codigoDestino);

                    // Crear Label
                    Label lbl = new Label();
                    lbl.Text = monedaDestinoStr.Split('-')[1].Trim() + " - " + monedaDestinoStr.Split('-')[0].Trim();
                    lbl.Location = new Point(15, yOffset);
                    lbl.AutoSize = true;

                    //Crear TextBox
                    TextBox txt = new TextBox();
                    txt.Text = $"{simbolo} {resultado:N2}";
                    txt.Location = new Point(180, yOffset - 3);
                    txt.ReadOnly = true;
                    txt.TextAlign = HorizontalAlignment.Right;

                    // Agregar al GroupBox
                    grpConversiones.Controls.Add(lbl);
                    grpConversiones.Controls.Add(txt);

                    yOffset += 35; // Incrementar yOffset para el siguiente control (sigo sin entender)
                }
            }
        }

    }
}