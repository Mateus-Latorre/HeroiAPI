using HeroiAPI.BdContextHeroi;
using HeroiAPI.Interfaces;
using HeroiAPI.Models;

namespace HeroiAPI.Repositories;

public class HeroiRepository : IHeroiRepository
{
    private readonly HeroiContext _context;
    public HeroiRepository(HeroiContext context)
    {
        _context = context;
    }

    public void Atualizar(Guid id, Heroi heroi)
    {
        var heroiBuscado = _context.Herois.Find(id);
        if(heroiBuscado != null)
        {
            heroiBuscado.Nome = String.IsNullOrWhiteSpace(heroi.Nome) ? heroiBuscado.Nome : heroi.Nome;
            heroiBuscado.Poder = String.IsNullOrWhiteSpace(heroi.Poder) ? heroiBuscado.Poder : heroi.Poder;
            heroiBuscado.IdEquipe = heroi.IdEquipe;
            _context.Herois.Update(heroiBuscado);
            _context.SaveChanges();
        }
    }

    public Heroi BuscarPorId(Guid id)
    {
        return _context.Herois.Find(id)!;
    }

    public void Cadatrar(Heroi heroi)
    {
        _context.Herois.Add(heroi);
        _context.SaveChanges();
    }

    public void Deletar(Guid id)
    {
        var heroiBuscado = _context.Herois.Find(id);
        if(heroiBuscado != null)
        {
            _context.Herois.Remove(heroiBuscado);
            _context.SaveChanges();
        }
    }

    public List<Heroi> Listar()
    {
        return _context.Herois.ToList();
    }
}
