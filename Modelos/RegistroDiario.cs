using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DiarioBienestar.Modelos
{
    class RegistroDiario
    {
        public DateTime Fecha {  get; set; }
        public string Nota { get; set; }
        public double NivelActividad { get; set; }
        public int NivelEnergia { get; set; }

        public string Carita => $"carita{NivelEnergia}.png";

        public string ColorDeFondo { get; set; }

        public RegistroDiario() { }
        public RegistroDiario(DateTime fecha, string nota, double nivelActividad, int nivelEnergia, string colorDeFondo)
        {
            Fecha = fecha;
            Nota = nota;
            NivelActividad = nivelActividad;
            NivelEnergia = nivelEnergia;
            ColorDeFondo = colorDeFondo;
        }

        public override bool Equals(object? obj)
        {
            return obj is RegistroDiario diario &&
                   Fecha == diario.Fecha;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Fecha);
        }
    }
}
