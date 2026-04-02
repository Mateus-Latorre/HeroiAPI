using HeroiAPI.Models;

namespace HeroiAPI.Interfaces;

public interface IHeroiRepository
{
        void Cadatrar(Heroi heroi);
        void Atualizar(Guid id, Heroi heroi);
        void Deletar(Guid id);
        Heroi BuscarPorId(Guid id);
        List<Heroi> Listar();
}
