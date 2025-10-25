using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class TipoTurismoBusiness
    {
        private TipoTurismoData tipoTurismoData = new TipoTurismoData();
        public List<TipoTurismoEntity> getAll()
        {
            try
            {
              return tipoTurismoData.getAll();
            }catch(Exception ex)
            {
                throw;
            }
        }

        public TipoTurismoEntity getById(int id)
        {
            return tipoTurismoData.getById(id);
        }
    }
}
