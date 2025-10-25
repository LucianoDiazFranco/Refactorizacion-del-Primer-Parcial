using Entity;
using Mapper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class TipoTurismoData
    {
        public List<TipoTurismoEntity> getAll()
        {
            try
            {
                List<TipoTurismoEntity> tiposTurismo = new List<TipoTurismoEntity>();
                string conectionString = ConfigurationManager.ConnectionStrings["ModeloParcialConn"].ConnectionString;
                using (SqlConnection conection = new SqlConnection(conectionString))
                {
                    conection.Open();
                    string query = "Select ID_TIPO_TURISMO, DESCRIPCION FROM TIPO_TURISMO";
                    using (SqlCommand sqlCommand = new SqlCommand(query, conection))
                    {
                        using (SqlDataReader reader = sqlCommand.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                TipoTurismoEntity turismo = TipoTurismoMapper.Map(reader);
                                tiposTurismo.Add(turismo);
                            }
                        }
                    }
                }
                return tiposTurismo;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public TipoTurismoEntity getById(int id)
        {
            try
            {
                TipoTurismoEntity tipoTurismo = null;
                string conectionString = ConfigurationManager.ConnectionStrings["ModeloParcialConn"].ConnectionString;
                using (SqlConnection conection = new SqlConnection(conectionString))
                {
                    conection.Open();
                    string query = "Select ID_TIPO_TURISMO, DESCRIPCION FROM TIPO_TURISMO WHERE ID_TIPO_TURISMO = @IdTipoTurismo";
                    using (SqlCommand sqlCommand = new SqlCommand(query, conection))
                    {
                        sqlCommand.Parameters.AddWithValue("@IdTipoTurismo", id);
                        using (SqlDataReader reader = sqlCommand.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                tipoTurismo = TipoTurismoMapper.Map(reader);
                            }
                        }
                    }
                }
                return tipoTurismo;
            }
            catch (Exception ex)
            {
                throw;
            }

        }
    }
}
