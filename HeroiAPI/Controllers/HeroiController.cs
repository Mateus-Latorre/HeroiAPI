using HeroiAPI.DTO;
using HeroiAPI.Interfaces;
using HeroiAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HeroiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HeroiController : ControllerBase
    {
        private readonly IHeroiRepository _heroiRepository;
        public HeroiController(IHeroiRepository heroiRepository)
        {
            _heroiRepository = heroiRepository;
        }
         [HttpGet]
         public IActionResult Listar()
         {
             try
             {
                 return Ok(_heroiRepository.Listar());
             }
             catch (Exception erro)
             {
                 return BadRequest(erro.Message);
             }

        }
        [HttpGet("{id}")]
        public IActionResult BuscarPorId(Guid id)
        {
            try
            {
                return Ok(_heroiRepository.BuscarPorId(id));
            }
            catch (Exception erro)
            {
                return BadRequest(erro.Message);
            }
        }
         [HttpPost]
         public IActionResult Cadastrar(HeroiDTO heroi)
         {
             try
             {
                var novoHeroi = new Heroi
                {
                    Nome = heroi.Nome!,
                    Poder = heroi.Poder!,
                    IdEquipe = heroi.IdEquipe
                };  
                 _heroiRepository.Cadatrar(novoHeroi);
                 return StatusCode(201);
             }
             catch (Exception erro)
             {
                 return BadRequest(erro.Message);
             }
         }
         [HttpPut("{id}")]
         public IActionResult Atualizar(Guid id, HeroiDTO heroi)
         {
             try
             {
                var novoHeroi = new Heroi
                {
                    Nome = heroi.Nome!,
                    Poder = heroi.Poder!,
                    IdEquipe = heroi.IdEquipe
                };
                 _heroiRepository.Atualizar(id, novoHeroi);
                 return NoContent();
             }
             catch (Exception erro)
             {
                 return BadRequest(erro.Message);
             }
         }
         [HttpDelete("{id}")]
         public IActionResult Deletar(Guid id)
         {
             try
             {
                 _heroiRepository.Deletar(id);
                 return NoContent();
             }
             catch (Exception erro)
             {
                 return BadRequest(erro.Message);
             }
        }
    }
}
