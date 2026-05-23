using Portafolio.Models;

namespace Portafolio.Servicios
{
    
    public class RepositorioProyectos : IRepositorioProyectos
    {
        public List<ProyectoDTO> ObtenerProyectos()
        {
            return new List<ProyectoDTO>() {new ProyectoDTO{
                Titulo ="Parejas de cartas",
                Descripcion="Juego de hayar las parejas de cartas en diferentes niveles",
                Enlace=""
            },
            new ProyectoDTO{
                Titulo ="Sistema MM1 y MM2",
                Descripcion="Simulador de sistema MM1 y MM2",
                Enlace=""
            }


            };
        }
    }
}
