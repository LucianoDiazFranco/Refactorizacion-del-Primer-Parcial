using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class EntradaBusiness
    {
        private EntradaData entradaData = new EntradaData();
        private TipoTurismoBusiness tipoTurismoBusiness = new TipoTurismoBusiness();
        public void guardarEntrada(EntradaEntity entrada)
        {
            try
            {
                EntradaEntity entradaDb = getByDniFecha(entrada.DniPasaporte,entrada.FechaValidez);
                if (entradaDb != null)
                {
                    throw new Exception("No puede existir una entrada con el mismo dni y fecha de vigencia");
                }
                if (entrada.DniPasaporte.Length < 5)
                {
                    throw new Exception("El dni o pasaporte es incorrecto");
                }
                if (entrada.FechaValidez < DateTime.Today)
                {
                    throw new Exception("La fecha de validez es anterior a la fecha de hoy");
                }
                if (entrada.TipoTurismo == null)
                {
                    throw new Exception("Se requiere el tipo de turismo");
                }
                if (entrada.Monto <= 0)
                {
                    throw new Exception("El monto debe ser mayor que cero");
                }

                TipoTurismoEntity tipoTurismoEntrada = tipoTurismoBusiness.getById(entrada.TipoTurismo.IdTipoTurismo);
                if(tipoTurismoEntrada == null)
                {
                    throw new Exception("Tipo de turismo inexistente");
                }

                if (tipoTurismoEntrada.Descripcion == "Nacional" || tipoTurismoEntrada.Descripcion == "Mercosur")
                {
                    entrada.Monto = entrada.Monto  * 1.21;
                }else if (tipoTurismoEntrada.Descripcion == "Extranjero")
                {
                    entrada.Monto = entrada.Monto * 1.08;
                }

                entrada.FechaRegistro = DateTime.Now;
                entradaData.guardarEntrada(entrada);

            }
            catch (Exception ex)
            {
                throw;
            }

        }

        private EntradaEntity getByDniFecha(string dniPasaporte, DateTime fechaValidez)
        {
            try
            {
                return entradaData.getByDniFecha(dniPasaporte, fechaValidez);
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
                return entradaData.getAll();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void eliminarEntrada(int idEntrada)
        {
            try
            {
                EntradaEntity entradaSeleccionada = getById(idEntrada);
                if (entradaSeleccionada == null)
                {
                    throw new Exception("No existe la entrada seleccionada");
                }
                entradaData.eliminarEntrada(idEntrada);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void extenderVigencia(int idEntrada, DateTime nuevaFechaValidez)
        {
            try
            {
                if (idEntrada <= 0)
                {
                    throw new Exception("El ID debe ser mayor que cero");
                }

                EntradaEntity entradaSeleccionada = getById(idEntrada);
                if (entradaSeleccionada == null)
                {
                    throw new Exception("No existe la entrada seleccionada");
                }

                if (nuevaFechaValidez < entradaSeleccionada.FechaValidez)
                {
                    throw new Exception("No se permite ingresar una fecha anterior a la fecha de vigencia actual");
                }

                if (nuevaFechaValidez < DateTime.Today)
                {
                    throw new Exception("La nueva fecha de validez es anterior a la fecha de hoy");
                }
                entradaData.extenderVigencia(idEntrada, nuevaFechaValidez);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private EntradaEntity getById(int idEntrada)
        {
            try
            {
                return entradaData.getById(idEntrada);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
