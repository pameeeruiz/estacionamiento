using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace estacionamiento.Clases
{
    /// <summary>
    /// Gutierrez Ruiz Evelyn Pamela 12/03/2026
    /// Esta clase representa un lugar de estacionamiento en el sistema, con propiedades como el numero del lugar, el tipo, el precio por hora y si esta ocupado o no. 
    /// tiene un método para mostrar la información del lugar, incluyendo su estado (ocupado o libre).
    /// </summary>
    internal class LugarEstacionamiento
    {
        public int NumeroLugar { get; set; }
        public string Tipo { get; set; }
        public double PrecioPorHora { get; set; }
        public bool Ocupado { get; set; }

        public LugarEstacionamiento (int NumeroLugar, string tipo, double preciohora, bool ocupado) 
        {
            this.NumeroLugar = NumeroLugar;
            this.Tipo = tipo;
            this.PrecioPorHora = preciohora;
            this.Ocupado = ocupado;
        }

        public void MostrarInfo()
        {
            string estado;

            if (Ocupado)
                estado = "OCUPADO";
            else
                estado = "LIBRE";

            Console.WriteLine("Lugar: " + NumeroLugar +
                              " Tipo: " + Tipo +
                              " Precio: $" + PrecioPorHora +
                              " Estado: " + estado);
        }
    }
}
