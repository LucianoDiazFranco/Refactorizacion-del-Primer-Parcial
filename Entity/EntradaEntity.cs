using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class EntradaEntity
    {
        private int idEntrada;
        private string dniPasaporte;
        private double monto;
        private DateTime fechaRegistro;
        private DateTime fechaValidez;
        private TipoTurismoEntity tipoTurismo;
        public int IdEntrada { get => idEntrada; set => idEntrada = value; }
        public string DniPasaporte { get => dniPasaporte; set => dniPasaporte = value; }
        public double Monto { get => monto; set => monto = value; }
        public DateTime FechaRegistro { get => fechaRegistro; set => fechaRegistro = value; }
        public DateTime FechaValidez { get => fechaValidez; set => fechaValidez = value; }
        public TipoTurismoEntity TipoTurismo { get => tipoTurismo; set => tipoTurismo = value; }
    }
}
