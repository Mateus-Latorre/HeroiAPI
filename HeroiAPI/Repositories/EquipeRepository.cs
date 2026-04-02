using HeroiAPI.BdContextHeroi;
using HeroiAPI.Interfaces;
using HeroiAPI.Models;

namespace HeroiAPI.Repositories;

public class EquipeRepository : IEquipeRepository
{
    private readonly HeroiContext _context;

    public EquipeRepository(HeroiContext context)
    {
        _context = context;
    }

    public void Atualizar(Guid id, Equipe equipe)
    {
        var equipeBuscada = _context.Equipes.Find(id);
        if (equipeBuscada != null)
        {
            equipeBuscada.Nome = String.IsNullOrWhiteSpace(equipe.Nome) ? equipeBuscada.Nome : equipe.Nome;
            equipeBuscada.Descricao = String.IsNullOrWhiteSpace(equipe.Descricao) ? equipeBuscada.Descricao : equipe.Descricao;
            _context.Equipes.Update(equipeBuscada);
            _context.SaveChanges();
        }
    }

    public Equipe BuscarPorId(Guid id)
    {
       return _context.Equipes.Find(id)!;
    }

    public void Cadatrar(Equipe equipe)
    {
        _context.Equipes.Add(equipe);
        _context.SaveChanges();
    }

    public void Deletar(Guid id)
    {
        var equipeBuscada = _context.Equipes.Find(id);
        if (equipeBuscada != null)
        {
            _context.Equipes.Remove(equipeBuscada);
            _context.SaveChanges();
        }
    }

    public List<Equipe> Listar()
    {
        return _context.Equipes.ToList();
    }
}
