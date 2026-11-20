using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL
{
    public class BLLTipoCuerpo
    {
        private MapperTipo MAPPER = new MapperTipo();
        private MapperCuerpoCeleste MAPPER_CUERPO = new MapperCuerpoCeleste();

        public List<TipoCuerpo> ListarTipos() => MAPPER.Listar();
        public void Alta(TipoCuerpo t) => MAPPER.Alta(t);
        public void Modificar(TipoCuerpo t) => MAPPER.Modificar(t);

        public void Baja(int id)
        {

            if (MAPPER_CUERPO.Listar().Any(c => c.TipoCuerpo.Id == id))
            {
                throw new Exception("No se puede borrar");
            }

            MAPPER.Baja(id);
        }
    }
}
