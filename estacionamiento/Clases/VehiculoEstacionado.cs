using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace estacionamiento.Clases
{
    /// <summary>
    /// Gutierrez Ruiz Evelyn Pamela 12/03/2026
    /// esta clase representa un vehiculo estacionado en el sistema, con propiedades como la placa, el nombre del cliente, el lugar asignado y la hora de entrada. 
    /// tiene métodos para calcular el tiempo de estacionamiento y el costo total basado en una tarifa por hora.
    /// </summary>
    internal class VehiculoEstacionado
    {
        public string Placa { get; set; }
        public string NombreCliente { get; set; }
        public int LugarAsignado { get; set; }
        public DateTime HoraEntrada { get; set; }

        public double tarifaPorHora { get; set; }

        public VehiculoEstacionado(string placa, string nombre, int lugarasig, DateTime horaentrada)
        { 
            this.Placa = placa;
            this.NombreCliente = nombre;
            this.LugarAsignado = lugarasig;
            this.HoraEntrada = horaentrada;
        }

        public double CalcularTiempo()
        {
            
            int horas = DateTime.Now.Hour - HoraEntrada.Hour;
            if (horas == 0)
            {
                horas = 1;   
            }
            return horas;
        }

        public double CalcularCosto(double tarifaPorHora)
        {
            return CalcularTiempo() * tarifaPorHora;
        }
    }
}
