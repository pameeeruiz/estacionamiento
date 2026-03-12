using estacionamiento.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace estacionamiento
{
    /// <summary>
    /// Gutierrez Ruiz Evelyn Pamela 12/03/2026
    /// esta clase es el programa principal del sistema de estacionamiento, donde se inicializan los lugares y se maneja el menu para registrar entradas, salidas y mostrar la disponibilidad de los lugares y los vehiculos estacionados.
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            LugarEstacionamiento[,] lugares = new LugarEstacionamiento[3, 4];
            VehiculoEstacionado[] vehiculos = new VehiculoEstacionado[12];

           
            for (int j = 0; j < 4; j++)
            {
                lugares[0, j] = new LugarEstacionamiento(101 + j, "Economico", 20, false);
                lugares[1, j] = new LugarEstacionamiento(201 + j, "Preferencial", 35, false);
                lugares[2, j] = new LugarEstacionamiento(301 + j, "VIP", 50, false);
            }

            int opcion;

            do
            {
                Console.WriteLine("\n=== SISTEMA DE ESTACIONAMIENTO ===");
                Console.WriteLine("1. Ver disponibilidad de lugares");
                Console.WriteLine("2. Registrar entrada de vehiculo");
                Console.WriteLine("3. Registrar salida de vehiculo");
                Console.WriteLine("4. Ver vehiculos estacionados");
                Console.WriteLine("5. Salir");

                Console.Write("Opcion:  ");
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Ingresa solo los numeros del menu");
                    opcion = 0;
                }

                switch (opcion)
                {

                    case 1:

                        Console.WriteLine("\n--- DISPONIBILIDAD ---");

                        for (int i = 0; i < 3; i++)
                        {
                            for (int j = 0; j < 4; j++)
                            {
                                lugares[i, j].MostrarInfo();
                            }
                        }

                        break;

                    case 2:

                        try
                        {
                            bool lleno = true;

                            for (int i = 0; i < 12; i++)
                            {
                                if (vehiculos[i] == null)
                                {
                                    lleno = false;
                                }
                            }

                            if (lleno)
                            {
                                Console.WriteLine("El estacionamiento esta lleno");
                                break;
                            }

                            Console.WriteLine("\n--- REGISTRAR ENTRADA ---");

                            Console.Write("Placa: ");
                            string placa = Console.ReadLine();

                            Console.Write("Nombre cliente: ");
                            string nombre = Console.ReadLine();

                            Console.Write("Numero de lugar: ");
                            int lugar = int.Parse(Console.ReadLine());

                            bool lugaexist = false;

                            for (int i = 0; i < 3; i++)
                            {
                                for (int j = 0; j < 4; j++)
                                {

                                    if (lugares[i, j].NumeroLugar == lugar)
                                    {

                                        lugaexist = true;
                                        if (lugares[i, j].Ocupado)
                                        {
                                            Console.WriteLine("El lugar ya esta ocupado");
                                        }
                                        else
                                        {
                                            for (int k = 0; k < 12; k++)
                                            {

                                                if (vehiculos[k] == null)
                                                {
                                                    vehiculos[k] = new VehiculoEstacionado(placa, nombre, lugar, DateTime.Now);

                                                    lugares[i, j].Ocupado = true;

                                                    Console.WriteLine("Vehiculo registrado correctamente");

                                                    break;
                                                }

                                            }
                                        }

                                    }

                                }
                            }
                            if (!lugaexist)
                            {
                                Console.WriteLine("El numero de lugar no existe");
                            }

                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }

                        break;

                    case 3:

                        Console.WriteLine("\n--- REGISTRAR SALIDA ---");

                        Console.Write("Placa del vehiculo: ");
                        string placaSalida = Console.ReadLine();

                        for (int i = 0; i < 12; i++)
                        {

                            if (vehiculos[i] != null && vehiculos[i].Placa == placaSalida)
                            {

                                int lugarBuscado = vehiculos[i].LugarAsignado;

                                for (int x = 0; x < 3; x++)
                                {
                                    for (int y = 0; y < 4; y++)
                                    {

                                        if (lugares[x, y].NumeroLugar == lugarBuscado)
                                        {

                                            double costo = vehiculos[i].CalcularCosto(lugares[x, y].PrecioPorHora);

                                            Console.WriteLine("Cliente: " + vehiculos[i].NombreCliente);
                                            Console.WriteLine("Horas estacionado: " + vehiculos[i].CalcularTiempo());
                                            Console.WriteLine("Total a pagar: $" + costo);

                                            lugares[x, y].Ocupado = false;

                                            vehiculos[i] = null;

                                            Console.WriteLine("Salida registrada");

                                        }

                                    }
                                }

                            }

                        }

                        break;

                    case 4:

                        Console.WriteLine("\n--- VEHICULOS ESTACIONADOS ---");

                        for (int i = 0; i < 12; i++)
                        {
                            if (vehiculos[i] != null)
                            {
                                Console.WriteLine("Placa: " + vehiculos[i].Placa +
                                                  " Cliente: " + vehiculos[i].NombreCliente +
                                                  " Lugar: " + vehiculos[i].LugarAsignado +
                                                  " Hora entrada: " + vehiculos[i].HoraEntrada);
                            }
                        }

                        break;

                }

            } while (opcion != 5);

            Console.WriteLine("Programa finalizado, gracias por usar el sistema de estacionamiento CCC");
        }
    }
    
}
