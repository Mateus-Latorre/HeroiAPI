using HeroiAPI.BdContextHeroi;
using HeroiAPI.Interfaces;
using HeroiAPI.Models;

namespace HeroiAPI.Repositories;

public class MissaoRepository : IMissaoRepository
{
    private readonly HeroiContext _context;
    public MissaoRepository(HeroiContext context)
    {
        _context = context;
    }

    public void Atualizar(Guid id, Missao missao)
    {
        var missaoBuscada = _context.Missaos.Find(id);
        if(missaoBuscada != null)
        {
            missaoBuscada.Nome = String.IsNullOrWhiteSpace(missao.Nome) ? missaoBuscada.Nome : missao.Nome;
            missaoBuscada.Descricao = String.IsNullOrWhiteSpace(missao.Descricao) ? missaoBuscada.Descricao : missao.Descricao;
            missaoBuscada.IdEquipe = missao.IdEquipe;
            missaoBuscada.IdHeroi = missao.IdHeroi;
            _context.Missaos.Update(missaoBuscada);
            _context.SaveChanges();
        }

    }

    public Missao BuscarPorId(Guid id)
    {
        return _context.Missaos.Find(id)!;
    }

    public void Cadastrar(Missao missao)
    {
         _context.Missaos.Add(missao);
         _context.SaveChanges();
    }

    public void Deletar(Guid id)
    {
        var missaoBuscada = _context.Missaos.Find(id);
        if(missaoBuscada != null)
        {
            _context.Missaos.Remove(missaoBuscada);
            _context.SaveChanges();
        }
    }

    public List<Missao> Listar()
    {
        return _context.Missaos.ToList();  
    }
}
