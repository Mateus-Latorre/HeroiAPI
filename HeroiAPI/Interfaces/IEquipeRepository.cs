using HeroiAPI.Models;

namespace HeroiAPI.Interfaces;

public interface IEquipeRepository
{
    void Cadatrar(Equipe equipe);
    void Atualizar(Guid id, Equipe equipe);
    void Deletar(Guid id);
    Equipe BuscarPorId(Guid id);
    List<Equipe> Listar();
}
