using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MapperTipo
    {
        private Acceso ACCESO = Acceso.Instancia;

        public List<TipoCuerpo> Listar()
        {
            try
            {
                List<TipoCuerpo> listaTipos = new List<TipoCuerpo>();

                foreach (DataRow FILA in ACCESO.DS.Tables["TIPO"].Rows)
                {
                    TipoCuerpo TIPO = new TipoCuerpo();
                    TIPO.Id = Convert.ToInt32(FILA["id_tipo"]);
                    TIPO.Nombre = FILA["Tipo"].ToString().Trim();

                    listaTipos.Add(TIPO);
                }

                return listaTipos;
            }
            catch (Exception){throw new Exception("Error al listar tipos.");}
        }

        public void Alta(TipoCuerpo t)
        {
            try
            {
                DataTable DT = ACCESO.DS.Tables["TIPO"];
                DataRow ROW = DT.NewRow();
                ROW["TIPO"] = t.Nombre;
                DT.Rows.Add(ROW);
                ACCESO.Guardar("TIPO");
            }
            catch (Exception ex) {throw new Exception(ex.Message);}
        }

        public void Modificar(TipoCuerpo t)
        {
            try
            {
                DataRow ROW = ACCESO.DS.Tables["TIPO"].Rows.Find(t.Id);
                ROW["TIPO"] = t.Nombre;
                ACCESO.Guardar("TIPO");
            }
            catch (Exception ex) {throw new Exception(ex.Message);}
        }

        public void Baja(int id)
        {
            try
            {
                DataRow ROW = ACCESO.DS.Tables["TIPO"].Rows.Find(id);
                if (ROW != null)
                {
                    ROW.Delete();
                    ACCESO.Guardar("TIPO");
                }
            }
            catch (Exception ex) { throw new Exception(ex.Message);}
        }
    }
}
