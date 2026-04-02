using HeroiAPI.DTO;
using HeroiAPI.Models;

namespace HeroiAPI.Interfaces;

public interface IMissaoRepository
{
    void Cadastrar(Missao missao);
    void Atualizar(Guid id, Missao missao);
    void Deletar(Guid id);
    Missao BuscarPorId(Guid id);
    List<Missao> Listar();
}
