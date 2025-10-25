using Entity;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mapper
{
    public class TipoTurismoMapper
    {
        public static TipoTurismoEntity Map(SqlDataReader reader)
        {
            return new TipoTurismoEntity()
            {
                IdTipoTurismo = Convert.ToInt32(reader["ID_TIPO_TURISMO"]),
                Descripcion = reader["DESCRIPCION"].ToString()
            };

        }
    }
}
