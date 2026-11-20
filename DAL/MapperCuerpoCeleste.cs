using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace DAL
{
    public class MapperCuerpoCeleste
    {
        private Acceso ACCESO = Acceso.Instancia;

        private MapperTipo MAPPER = new MapperTipo();

        public List<CuerpoCeleste> Listar()
        {
            try
            {
                ACCESO.Cargar();
                List<TipoCuerpo> listaTipos = MAPPER.Listar();
                List<CuerpoCeleste> listaCuerpos = new List<CuerpoCeleste>();

                foreach (DataRow FILA in ACCESO.DS.Tables["CUERPO_CELESTE"].Rows)
                {
                    int idTipo = Convert.ToInt32(FILA["ID_TIPO"]);

                    CuerpoCeleste cuerpo = new CuerpoCeleste();
                    cuerpo.Id = Convert.ToInt32(FILA["ID_CUERPO"]);
                    cuerpo.Nombre = FILA["NOMBRE"].ToString().Trim();
                    cuerpo.TipoCuerpo = listaTipos.Find(t => t.Id == idTipo);

                    listaCuerpos.Add(cuerpo);
                }

                foreach (DataRow FILA in ACCESO.DS.Tables["SATELITE"].Rows)
                {
                    int idPlaneta = Convert.ToInt32(FILA["ID_PLANETA"]);
                    int idSatelite = Convert.ToInt32(FILA["ID_SATELITE"]);

                    CuerpoCeleste planeta = listaCuerpos.Find(c => c.Id == idPlaneta);
                    CuerpoCeleste satelite = listaCuerpos.Find(c => c.Id == idSatelite);

                    if (planeta != null && satelite != null)
                    {
                        planeta.Satelites.Add(satelite);
                    }
                }

                return listaCuerpos;
            }
            catch (Exception ex){throw new Exception(ex.Message);}
        }

        public void Alta(CuerpoCeleste c)
        {
            try
            {
                DataTable DT = ACCESO.DS.Tables["CUERPO_CELESTE"];
                DataRow ROW = DT.NewRow();

                ROW["NOMBRE"] = c.Nombre;
                ROW["ID_TIPO"] = c.TipoCuerpo.Id;

                DT.Rows.Add(ROW);
                ACCESO.Guardar("CUERPO_CELESTE");
            }
            catch (Exception ex){throw new Exception(ex.Message);}
        }

        public void Modificar(CuerpoCeleste c)
        {
            try
            {
                DataRow ROW = ACCESO.DS.Tables["CUERPO_CELESTE"].Rows.Find(c.Id);
                ROW["NOMBRE"] = c.Nombre;
                ROW["ID_TIPO"] = c.TipoCuerpo.Id;

                ACCESO.Guardar("CUERPO_CELESTE");
            }
            catch (Exception ex){throw new Exception(ex.Message);}
        }

        public void Baja(int id)
        {
            try
            {
                DataRow ROW = ACCESO.DS.Tables["CUERPO_CELESTE"].Rows.Find(id);
                if (ROW != null)
                {
                    ROW.Delete();
                    ACCESO.Guardar("CUERPO_CELESTE");
                }
            }
            catch (Exception ex){throw new Exception(ex.Message);}
        }

        public void AgregarSatelite(int idPlaneta, int idSatelite)
        {
            try
            {
                DataTable dt = ACCESO.DS.Tables["SATELITE"];
                if (dt.Rows.Find(new object[] { idPlaneta, idSatelite }) != null)
                {
                    throw new Exception("Ya existe esa relación.");
                }

                dt.Rows.Add(idPlaneta, idSatelite);
                ACCESO.Guardar("SATELITE");
            }
            catch (Exception ex){throw ex;}
        }

        public void QuitarSatelite(int idPlaneta, int idSatelite)
        {
            try
            {
                DataRow Row = ACCESO.DS.Tables["SATELITE"].Rows.Find(new object[] { idPlaneta, idSatelite });
                if (Row != null)
                {
                    Row.Delete();
                    ACCESO.Guardar("SATELITE");
                }
            }
            catch (Exception ex){throw new Exception(ex.Message);}
        }
    }
}

