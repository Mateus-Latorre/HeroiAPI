using HeroiAPI.DTO;
using HeroiAPI.Interfaces;
using HeroiAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HeroiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MissaoController : ControllerBase
    {
        private readonly IMissaoRepository _missaoRepository;
        public MissaoController(IMissaoRepository missaoRepository)
        {
            _missaoRepository = missaoRepository;
        }
        [HttpGet]
        public IActionResult Listar()
        {
            try
            {
                return Ok(_missaoRepository.Listar());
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
                return Ok(_missaoRepository.BuscarPorId(id));
            }
            catch (Exception erro)
            {
                return BadRequest(erro.Message);
            }
        }
        [HttpPost]
        public IActionResult Cadastrar(MissaoDTO missao)
        {
            try
            {
                var novaMissao = new Missao
                {
                    Nome = missao.Nome!,
                    Descricao = missao.Descricao!,
                    IdEquipe = missao.IdEquipe,
                    IdHeroi = missao.IdHeroi
                };
                _missaoRepository.Cadastrar(novaMissao);
                return StatusCode(201);
            }
            catch (Exception erro)
            {
                return BadRequest(erro.Message);
            }
        }
        [HttpPut("{id}")]
        public IActionResult Atualizar(Guid id, MissaoDTO missao)
        {
            try
            {
                var novaMissao = new Missao
                {
                    Nome = missao.Nome!,
                    Descricao = missao.Descricao!,
                    IdEquipe = missao.IdEquipe,
                    IdHeroi = missao.IdHeroi
                };
                _missaoRepository.Atualizar(id, novaMissao);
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
                _missaoRepository.Deletar(id);
                return NoContent();
            }
            catch (Exception erro)
            {
                return BadRequest(erro.Message);
            }
        }
    }
}
