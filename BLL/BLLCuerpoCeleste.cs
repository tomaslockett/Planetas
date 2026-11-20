using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BLL
{
    public class BLLCuerpoCeleste
    {
        private MapperCuerpoCeleste MAPPER = new MapperCuerpoCeleste();

        public List<CuerpoCeleste> ListarActivos() => MAPPER.Listar();
        public List<CuerpoCeleste> ListarSatelites() => MAPPER.Listar().Where(c => c.TipoCuerpo.Nombre == "Satelite").ToList();

        public void Alta(CuerpoCeleste c) => MAPPER.Alta(c);
        public void Modificar(CuerpoCeleste c) => MAPPER.Modificar(c);

        public void Baja(CuerpoCeleste c)
        {
            try
            {
                if (c.Satelites.Count > 0)
                {
                    throw new Exception("Tiene satélites asociados.");
                }
                MAPPER.Baja(c.Id);
            }
            catch (Exception ex) { throw ex; }
        }

        public void AsignarSatelite(CuerpoCeleste principal, CuerpoCeleste satelite)
        {
            try
            {
                if (principal == null || satelite == null)
                {
                    throw new Exception("Seleccione ambos.");
                }
                if (principal.TipoCuerpo.Nombre != "Planeta")
                {
                    throw new Exception("Solo un satélite");
                }
                if (satelite.TipoCuerpo.Nombre != "Satelite")
                {
                    throw new Exception("El cuerpo a asignar debe ser un Satélite.");
                }
                if (MAPPER.Listar().Any(p => p.Satelites.Any(s => s.Id == satelite.Id)))
                {
                    throw new Exception("Ya orbita");
                }

                MAPPER.AgregarSatelite(principal.Id, satelite.Id);
            }
            catch (Exception ex) { throw ex; }
        }

        public void QuitarSatelite(CuerpoCeleste planeta, CuerpoCeleste satelite)
        {
            try
            {
                if (planeta == null || satelite == null)
                {
                    throw new Exception("Seleccione planeta y satélite.");
                }
                MAPPER.QuitarSatelite(planeta.Id, satelite.Id);
            }
            catch (Exception ex)
            { throw ex; }
        }
    }
}
