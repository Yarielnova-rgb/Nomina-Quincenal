using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp6
{
    public partial class Form1 : Form
    {
        // Constantes (const): valores fijos en tiempo de compilación, evitan "números mágicos" repetidos
        const int HORAS_REGULARES = 88;             // umbral de horas regulares por quincena
        const double RECARGO_EXTRA = 1.35;          // factor multiplicador de la hora extra (tarifa + 35 %)
        const double INCENTIVO_TRANSPORTE = 1500;   // monto fijo en RD$ del incentivo de transporte
        const double TASA_AFP = 0.0287;             // tasa de AFP expresada en decimal (2.87 %)
        const double TASA_SFS = 0.0304;             // tasa de SFS expresada en decimal (3.04 %)

        // Tarifa por hora (RD$) asociada a cada cargo
        const double TARIFA_AUXILIAR = 180;
        const double TARIFA_TECNICO = 250;
        const double TARIFA_SUPERVISOR = 350;
        const double TARIFA_GERENTE = 500;

        // Límites inclusivos para validar las horas ingresadas
        const int HORAS_MIN = 1;
        const int HORAS_MAX = 120;

        // Variables a nivel de formulario (campos de la clase): conservan su valor
        // entre eventos, a diferencia de las variables locales de cada método
        int cantidadEmpleados = 0;      // contador de empleados registrados
        double totalBruto = 0;          // suma acumulada de los brutos
        double totalDeducciones = 0;    // suma acumulada de las deducciones
        double totalNeto = 0;           // suma acumulada de los netos

        public Form1()
        {
            // Construye y configura los controles definidos en Form1.Designer.cs
            InitializeComponent();
        }

        // Evento Load: se dispara una vez, antes de mostrar el formulario.
        // Se usa para poblar la colección Items del ComboBox.
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbCargo.Items.Add("Auxiliar");
            cmbCargo.Items.Add("Técnico");
            cmbCargo.Items.Add("Supervisor");
            cmbCargo.Items.Add("Gerente");
        }

        // Evento Click de btnRegistrar: valida la entrada, calcula bruto, deducciones
        // y neto, agrega el resultado al ListBox y actualiza los acumuladores
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // ----- Validaciones -----
            // Cada condición inválida muestra un MessageBox y termina el método con return
            // (cláusula de guarda), así el cálculo solo corre con datos correctos.

            // Trim() elimina espacios al inicio y al final; evita aceptar nombres en blanco
            if (txtEmpleado.Text.Trim() == "")
            {
                MessageBox.Show("Debe escribir el nombre del empleado.", "Validación");
                txtEmpleado.Focus();
                return;
            }

            // Se exige que al menos uno de los dos RadioButton tenga la propiedad Checked en true
            if (!rdbFijo.Checked && !rdbTemporal.Checked)
            {
                MessageBox.Show("Debe seleccionar el tipo de contrato.", "Validación");
                return;
            }

            // SelectedIndex vale -1 cuando el ComboBox no tiene ningún elemento seleccionado
            if (cmbCargo.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un cargo.", "Validación");
                return;
            }

            // int.TryParse devuelve false si el texto no es un entero válido (no lanza excepción);
            // si tiene éxito, guarda el valor convertido en la variable de salida "horas".
            // Luego se verifica que esté dentro del rango permitido.
            int horas;
            if (!int.TryParse(txtHoras.Text, out horas) || horas < HORAS_MIN || horas > HORAS_MAX)
            {
                MessageBox.Show("Las horas deben ser un número entero entre "
                    + HORAS_MIN + " y " + HORAS_MAX + ".", "Validación");
                txtHoras.Focus();
                return;
            }

            // ----- Selección de tarifa -----
            // SelectedItem es de tipo object; ToString() lo convierte al texto del cargo
            string cargo = cmbCargo.SelectedItem.ToString();
            double tarifa = 0;

            // switch compara el texto del cargo con cada case y asigna la tarifa correspondiente
            switch (cargo)
            {
                case "Auxiliar":
                    tarifa = TARIFA_AUXILIAR;
                    break;
                case "Técnico":
                    tarifa = TARIFA_TECNICO;
                    break;
                case "Supervisor":
                    tarifa = TARIFA_SUPERVISOR;
                    break;
                case "Gerente":
                    tarifa = TARIFA_GERENTE;
                    break;
            }

            // ----- Cálculo del pago -----
            // Variables locales: solo existen durante la ejecución de este evento
            double regular;
            double extra = 0;
            double incentivo = 0;
            double deducciones = 0;

            if (horas > HORAS_REGULARES)
            {
                // Se divide el total de horas: las primeras 88 se pagan a tarifa normal
                // y el excedente (horas - 88) se paga con el factor de recargo 1.35
                regular = HORAS_REGULARES * tarifa;
                extra = (horas - HORAS_REGULARES) * tarifa * RECARGO_EXTRA;
            }
            else
            {
                // Sin excedente: todas las horas son regulares y extra permanece en 0
                regular = horas * tarifa;
            }

            // El incentivo se agrega solo si el CheckBox está marcado (Checked == true)
            if (chkTransporte.Checked)
            {
                incentivo = INCENTIVO_TRANSPORTE;
            }

            // Bruto: ingreso total antes de deducciones
            double bruto = regular + extra + incentivo;

            // Las deducciones aplican solo al contrato Fijo. La base de cálculo es
            // regular + extra; el incentivo se excluye. Se aplica la suma de ambas tasas.
            if (rdbFijo.Checked)
            {
                deducciones = (regular + extra) * (TASA_AFP + TASA_SFS);
            }

            // Neto: monto final a pagar tras restar las deducciones
            double neto = bruto - deducciones;

            // ----- Salida a la interfaz -----
            // Se concatena el texto de la línea y se agrega a la colección Items del ListBox.
            // ToString("N2") formatea el número con separador de miles y 2 decimales.
            lstNomina.Items.Add(txtEmpleado.Text.Trim() + " · " + cargo
                + " · RD$ " + neto.ToString("N2"));

            // ----- Acumuladores -----
            // ++ incrementa el contador en 1; += suma el valor a la variable del formulario
            cantidadEmpleados++;
            totalBruto += bruto;
            totalDeducciones += deducciones;
            totalNeto += neto;

            // Se restablecen los controles de entrada para capturar el siguiente registro.
            // Clear() vacía el TextBox; SelectedIndex = -1 deselecciona el ComboBox.
            txtEmpleado.Clear();
            txtHoras.Clear();
            rdbFijo.Checked = false;
            rdbTemporal.Checked = false;
            cmbCargo.SelectedIndex = -1;
            chkTransporte.Checked = false;
            txtEmpleado.Focus();    // devuelve el cursor al campo del nombre
        }

        // Evento Click de btnResumen: lee los acumuladores y los muestra en los Label
        private void btnResumen_Click(object sender, EventArgs e)
        {
            // Validación: si el contador sigue en 0, no hay datos que resumir
            if (cantidadEmpleados == 0)
            {
                MessageBox.Show("No hay empleados registrados.", "Resumen");
                return;
            }

            // Los Label solo aceptan texto: se convierte cada número con ToString
            // y se le da formato de moneda con "N2" (miles y 2 decimales)
            lblEmpleados.Text = cantidadEmpleados.ToString();
            lblBruto.Text = "RD$ " + totalBruto.ToString("N2");
            lblDeducciones.Text = "RD$ " + totalDeducciones.ToString("N2");
            lblNeto.Text = "RD$ " + totalNeto.ToString("N2");
        }

        // Evento Click de btnLimpiar: restablece los controles y el estado interno
        // al mismo punto en que se encuentra el formulario al iniciar
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Controles de entrada y lista de resultados
            txtEmpleado.Clear();
            txtHoras.Clear();
            rdbFijo.Checked = false;
            rdbTemporal.Checked = false;
            cmbCargo.SelectedIndex = -1;
            chkTransporte.Checked = false;
            lstNomina.Items.Clear();    // elimina todos los elementos de la lista

            // Estado interno: reinicio de contador y acumuladores
            cantidadEmpleados = 0;
            totalBruto = 0;
            totalDeducciones = 0;
            totalNeto = 0;

            // Controles de salida: valores iniciales del resumen
            lblEmpleados.Text = "0";
            lblBruto.Text = "RD$ 0.00";
            lblDeducciones.Text = "RD$ 0.00";
            lblNeto.Text = "RD$ 0.00";

            txtEmpleado.Focus();
        }

        // Evento Click de btnSalir: finaliza la aplicación y cierra todas sus ventanas
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}