namespace HeroiAPI.DTO;

public class MissaoDTO
{
    public string? Nome { get; set; }
    public string? Descricao { get; set; }
    public Guid IdEquipe { get; set; }
    public Guid IdHeroi { get; set; }
}
