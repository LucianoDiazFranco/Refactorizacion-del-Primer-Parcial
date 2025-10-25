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
    public class EntradaData
    {
        private TipoTurismoData TipoTurismoData = new TipoTurismoData();
        public void eliminarEntrada(int idEntrada)
        {
            string conectionString = ConfigurationManager.ConnectionStrings["ModeloParcialConn"].ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(conectionString))
                {
                    con.Open();
                    string query = "DELETE FROM ENTRADA WHERE ID_ENTRADA = @NumeroEntrada";
                    using (SqlCommand command = new SqlCommand(query, con))
                    {
                        command.Parameters.AddWithValue("@NumeroEntrada", idEntrada);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void extenderVigencia(int idEntrada, DateTime nuevaFechaValidez)
        {
            string conectionString = ConfigurationManager.ConnectionStrings["ModeloParcialConn"].ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(conectionString))
                {
                    con.Open();
                    string query = "UPDATE ENTRADA SET FECHA_VALIDEZ = @FechaValidez WHERE ID_ENTRADA = @NumeroEntrada";
                    using (SqlCommand command = new SqlCommand(query, con))
                    {
                        command.Parameters.AddWithValue("@NumeroEntrada", idEntrada);
                        command.Parameters.AddWithValue("@FechaValidez", nuevaFechaValidez);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<EntradaEntity> getAll()
        {
            try
            {
                List<EntradaEntity> listaEntradas = new List<EntradaEntity>();
                string conectionString = ConfigurationManager.ConnectionStrings["ModeloParcialConn"].ConnectionString;

                using (SqlConnection con = new SqlConnection(conectionString))
                {
                    con.Open();
                    string query = "SELECT ID_ENTRADA, ID_TIPO_TURISMO, DNI_PASAPORTE, MONTO, FECHA_REGISTRO, FECHA_VALIDEZ FROM ENTRADA";
                    using (SqlCommand command = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                TipoTurismoEntity tipoTurismo = TipoTurismoData.getById(Convert.ToInt32(reader["ID_TIPO_TURISMO"].ToString()));
                                EntradaEntity entrada = EntradaMapper.Map(reader, tipoTurismo);
                                listaEntradas.Add(entrada);
                            }
                        }
                    }
                }
                return listaEntradas;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public EntradaEntity getByDniFecha(string dniPasaporte, DateTime fechaValidez)
        {
            try
            {
                string conectionString = ConfigurationManager.ConnectionStrings["ModeloParcialConn"].ConnectionString;

                using (SqlConnection con = new SqlConnection(conectionString))
                {
                    con.Open();
                    string query = "SELECT ID_ENTRADA, ID_TIPO_TURISMO, DNI_PASAPORTE, MONTO, FECHA_REGISTRO, FECHA_VALIDEZ FROM ENTRADA WHERE DNI_PASAPORTE = @DNI_PASAPORTE AND FECHA_VALIDEZ = @FECHA_VALIDEZ";
                    using (SqlCommand command = new SqlCommand(query, con))
                    {
                        command.Parameters.AddWithValue("@DNI_PASAPORTE", dniPasaporte);
                        command.Parameters.AddWithValue("@FECHA_VALIDEZ", fechaValidez);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                TipoTurismoEntity tipoTurismo = TipoTurismoData.getById(Convert.ToInt32(reader["ID_TIPO_TURISMO"].ToString()));
                                return EntradaMapper.Map(reader, tipoTurismo);
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public EntradaEntity getById(int id)
        {
            try
            {
                string conectionString = ConfigurationManager.ConnectionStrings["ModeloParcialConn"].ConnectionString;

                using (SqlConnection con = new SqlConnection(conectionString))
                {
                    con.Open();
                    string query = "SELECT ID_ENTRADA, ID_TIPO_TURISMO, DNI_PASAPORTE, MONTO, FECHA_REGISTRO, FECHA_VALIDEZ FROM ENTRADA WHERE ID_ENTRADA = @ID_ENTRADA";
                    using (SqlCommand command = new SqlCommand(query, con))
                    {
                        command.Parameters.AddWithValue("@ID_ENTRADA", id);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                TipoTurismoEntity tipoTurismo = TipoTurismoData.getById(Convert.ToInt32(reader["ID_TIPO_TURISMO"].ToString()));
                                return EntradaMapper.Map(reader, tipoTurismo);
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void guardarEntrada(EntradaEntity entrada)
        {
            string conectionString = ConfigurationManager.ConnectionStrings["ModeloParcialConn"].ConnectionString;

            try
            {
                using (SqlConnection connection = new SqlConnection(conectionString))
                {
                    connection.Open();
                    string insertQuery = "INSERT INTO ENTRADA (ID_TIPO_TURISMO, DNI_PASAPORTE, MONTO, FECHA_REGISTRO, FECHA_VALIDEZ) VALUES(@IdTipoTurismo, @DniPasaporte, @Monto, @FechaRegistro, @FechaValidez)";
                    using (SqlCommand command = new SqlCommand(insertQuery,connection))
                    {
                        command.Parameters.AddWithValue("@IdTipoTurismo", entrada.TipoTurismo.IdTipoTurismo);
                        command.Parameters.AddWithValue("@DniPasaporte", entrada.DniPasaporte);
                        command.Parameters.AddWithValue("@Monto", entrada.Monto);
                        command.Parameters.AddWithValue("@FechaRegistro", entrada.FechaRegistro);
                        command.Parameters.AddWithValue("@FechaValidez", entrada.FechaValidez);
                        command.ExecuteNonQuery();
                    }
                }
            }catch(Exception ex)
            {
                throw;
            }
        }
    }
}
