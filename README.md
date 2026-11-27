# Nómina Quincenal

## 1. Nombre y matrícula
- **Nombre:** Yariel Israel Nova Moreta
- **Matrícula:** 2025-0306

## 2. Descripción del programa
Aplicación de escritorio desarrollada en **C# (.NET Windows Forms)** para calcular el pago quincenal de empleados. Permite registrar el nombre, el tipo de contrato, el cargo, las horas trabajadas y el incentivo de transporte, calcular el pago neto de cada empleado, agregarlo a una lista y mostrar un resumen con los totales de la nómina en formato de pesos dominicanos (`RD$ 0.00`).

## 3. Datos de entrada
- **Nombre del empleado:** `txtEmpleado`.
- **Tipo de contrato:** `rdbFijo` o `rdbTemporal`.
- **Cargo:** `cmbCargo`, cargado al iniciar con Auxiliar, Técnico, Supervisor y Gerente.
- **Horas trabajadas:** `txtHoras`, número entero de **1 a 120**.
- **Incentivo de transporte:** `chkTransporte` (suma **RD$ 1,500.00**).

**Tarifas por hora (RD$):** Auxiliar 180 · Técnico 250 · Supervisor 350 · Gerente 500.

## 4. Proceso
- **Al cargar (`Load`):** llena el ComboBox con los cargos disponibles.
- **Registrar empleado:** valida los datos y calcula:
  - `regular` = horas (hasta 88) × tarifa.
  - `extra` = horas sobre 88 × tarifa × 1.35.
  - `incentivo` = 1,500 si el CheckBox está marcado.
  - `bruto` = regular + extra + incentivo.
  - `deducciones` = (regular + extra) × (2.87 % AFP + 3.04 % SFS), solo para contrato **Fijo** y sin incluir el incentivo. El contrato **Temporal** no tiene deducciones.
  - `neto` = bruto − deducciones.

  Luego agrega la línea al ListBox y actualiza los acumuladores (cantidad, bruto, deducciones y neto).
- **Mostrar resumen:** si no hay empleados registrados muestra un aviso; si los hay, presenta la cantidad y los totales.
- **Limpiar:** vacía los campos y la lista, reinicia los acumuladores y deja el resumen en su estado inicial.
- **Salir:** cierra la aplicación.

**Constantes usadas:** `HORAS_REGULARES = 88`, `RECARGO_EXTRA = 1.35`, `INCENTIVO_TRANSPORTE = 1500`, `TASA_AFP = 0.0287` y `TASA_SFS = 0.0304`.

## 5. Salida
- **Nómina registrada (`lstNomina`):** una línea por empleado con el formato `Nombre · Cargo · RD$ neto`.
- **Resumen (`lblEmpleados`, `lblBruto`, `lblDeducciones`, `lblNeto`):** cantidad de empleados y totales de bruto, deducciones y neto.
- **Mensajes de validación:** alertas con `MessageBox` si falta el nombre, el contrato o el cargo, si las horas no son un entero entre 1 y 120, o si se pide el resumen sin empleados registrados.

## 6. Capturas de pantalla del programa en ejecución

<img width="574" height="501" alt="image" src="https://github.com/user-attachments/assets/6e964299-a71b-4bb2-a513-14cdbcce58c3" />


<img width="570" height="502" alt="image" src="https://github.com/user-attachments/assets/cc6bb59b-6ef0-4cd2-9ef9-88b05397fc08" />


salida

(pega aquí la captura con al menos tres empleados registrados y el resumen)
