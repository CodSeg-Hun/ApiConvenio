using System.Threading.Tasks;
using ApiConvenio.Modelo;

namespace ApiConvenio.Repositorio.IRepositorio
{
    public interface IUsuariosEnMemoria
    {
        Task<UsuarioAPI> DameUsuario(LoginAPI login);
    }
}
