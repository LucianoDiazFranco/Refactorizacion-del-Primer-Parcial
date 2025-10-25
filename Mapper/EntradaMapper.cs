using Entity;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapper
{
    public class EntradaMapper
    {
        public static EntradaEntity Map(SqlDataReader reader, TipoTurismoEntity tipoTurismo)
        {
            return new EntradaEntity()
            {
                IdEntrada = Convert.ToInt32(reader["ID_ENTRADA"]),
                DniPasaporte = reader["DNI_PASAPORTE"].ToString(),
                Monto = Convert.ToDouble(reader["MONTO"]),
                FechaRegistro = Convert.ToDateTime(reader["FECHA_REGISTRO"]),
                FechaValidez = Convert.ToDateTime(reader["FECHA_VALIDEZ"]),
                TipoTurismo = tipoTurismo
            };

        }
    }
}
