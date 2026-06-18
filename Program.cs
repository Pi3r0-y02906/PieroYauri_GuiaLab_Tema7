using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PieroYauri_ProyectoIntegrador_Tema7
{
    class Producto
        {
            public string Codigo { get; set; }
            public string Nombre { get; set; }
            public int Stock { get; set; }
            public double Precio { get; set; }

            public Producto(string codigo, string nombre, int stock, double precio)
            {
                Codigo = codigo;
                Nombre = nombre;
                Stock = stock;
                Precio = precio;
            }
        }
    internal class Program
    {

        static List<Producto> inventario = new List<Producto>();

        static void Main(string[] args)
        {
            // Carga inicial de datos en memoria para las pruebas
            CargarDatosIniciales();

            bool continuar = true;
            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("   SISTEMA INTEGRADOR DE VENTAS E INVENTARIO      ");
                Console.WriteLine("   Desarrollador: Piero Matias Yauri Mayta       ");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Ver Catálogo de Productos y Stock");
                Console.WriteLine("2. Registrar Nueva Venta (Validación de Stock)");
                Console.WriteLine("3. Agregar Nuevo Producto al Inventario");
                Console.WriteLine("4. Salir del Sistema");
                Console.WriteLine("==================================================");
                Console.Write("Seleccione una opción (1-4): ");

                string opcion = Console.ReadLine();
                Console.WriteLine();

                switch (opcion)
                {
                    case "1":
                        MostrarCatalogo();
                        break;
                    case "2":
                        ProcesarVenta();
                        break;
                    case "3":
                        RegistrarProducto();
                        break;
                    case "4":
                        Console.WriteLine("Finalizando sistema... ¡Proyecto Integrador culminado!");
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("[ERROR] Opción no válida. Intente de nuevo.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        // =====================================================================
        // MÓDULOS DE PROGRAMACIÓN (FUNCIONES REUTILIZABLES)
        // =====================================================================

        static void CargarDatosIniciales()
        {
            inventario.Add(new Producto("P001", "Laptop Gamer", 10, 3500.00));
            inventario.Add(new Producto("P002", "Mouse Óptico", 50, 45.00));
            inventario.Add(new Producto("P003", "Teclado Mecánico", 25, 180.00));
        }

        static void MostrarCatalogo()
        {
            Console.WriteLine("--- REPORTE ACTUAL DE INVENTARIO ---");
            Console.WriteLine($"{"CÓDIGO",-10} {"PRODUCTO",-20} {"STOCK",-10} {"PRECIO (S/)",-10}");
            Console.WriteLine("------------------------------------------------------------");

            foreach (var prod in inventario)
            {
                Console.WriteLine($"{prod.Codigo,-10} {prod.Nombre,-20} {prod.Stock,-10} {prod.Precio:F2}");
            }
        }

        static void ProcesarVenta()
        {
            Console.WriteLine("--- MÓDULO DE PROCESAMIENTO DE VENTAS ---");
            Console.Write("Ingrese el código del producto a vender: ");
            string codigoBuscar = Console.ReadLine().Trim();

            // Validación de la cantidad (Prueba de entrada de datos)
            Console.Write("Ingrese la cantidad requerida: ");
            if (!int.TryParse(Console.ReadLine(), out int cantidadVenta) || cantidadVenta <= 0)
            {
                Console.WriteLine("\n[ERROR DE VALIDACIÓN] La cantidad debe ser un número entero mayor a cero.");
                return;
            }

            // Búsqueda del producto dentro de la lista dinámica
            Producto productoEncontrado = null;
            foreach (var prod in inventario)
            {
                if (prod.Codigo.Equals(codigoBuscar, StringComparison.OrdinalIgnoreCase))
                {
                    productoEncontrado = prod;
                    break;
                }
            }

            // Casos de prueba según requerimientos de la rúbrica
            if (productoEncontrado == null)
            {
                Console.WriteLine("\n[RESULTADO DE PRUEBA] Error: El código de producto no existe.");
            }
            else if (productoEncontrado.Stock < cantidadVenta)
            {
                Console.WriteLine($"\n[RESULTADO DE PRUEBA] Alerta: Stock insuficiente. Stock actual: {productoEncontrado.Stock}");
            }
            else
            {
                // Modificación del estado del dato en memoria
                productoEncontrado.Stock -= cantidadVenta;
                double totalPagar = cantidadVenta * productoEncontrado.Precio;

                Console.WriteLine($"\n[VENTA EXITOSA - PRUEBA VÁLIDA]");
                Console.WriteLine($"Producto: {productoEncontrado.Nombre}");
                Console.WriteLine($"Cantidad: {cantidadVenta}");
                Console.WriteLine($"Monto Total a pagar: S/ {totalPagar:F2}");
                Console.WriteLine("El stock se ha actualizado correctamente en la estructura de memoria.");
            }
        }

        static void RegistrarProducto()
        {
            Console.WriteLine("--- REGISTRO DE NUEVOS PRODUCTOS ---");
            Console.Write("Ingrese Código (Ej: P004): ");
            string cod = Console.ReadLine().Trim();
            Console.Write("Ingrese Nombre del Producto: ");
            string nom = Console.ReadLine().Trim();

            Console.Write("Ingrese Stock Inicial: ");
            if (!int.TryParse(Console.ReadLine(), out int stk) || stk < 0)
            {
                Console.WriteLine("[ERROR] El stock debe ser un entero válido.");
                return;
            }

            Console.Write("Ingrese Precio Unitario: ");
            if (!double.TryParse(Console.ReadLine(), out double prec) || prec <= 0)
            {
                Console.WriteLine("[ERROR] El precio debe ser un número positivo.");
                return;
            }

            // Inserción dinámica en la lista
            inventario.Add(new Producto(cod, nom, stk, prec));
            Console.WriteLine("\n[ÉXITO] Nuevo producto añadido a la estructura de datos dinámicos.");
        }
    }
}
