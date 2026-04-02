using HeroiAPI.DTO;
using HeroiAPI.Interfaces;
using HeroiAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HeroiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipeController : ControllerBase
    {
        private readonly IEquipeRepository _equipeRepository;
        public EquipeController(IEquipeRepository equipeRepository)
        {
            _equipeRepository = equipeRepository;
        }
        [HttpGet]
        public IActionResult Listar()
        {
            try
            {
                return Ok(_equipeRepository.Listar());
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
                return Ok(_equipeRepository.BuscarPorId(id));
            }
            catch (Exception erro)
            {
                return BadRequest(erro.Message);
            }

        }
        [HttpPost]
        public IActionResult Cadastrar(EquipeDTO equipe)
        {
            try
            {
                var novaEquipe = new Equipe
                {

                    Nome = equipe.Nome!,
                    Descricao = equipe.Descricao!
                };
                _equipeRepository.Cadatrar(novaEquipe);
                return StatusCode(201);
            }
            catch (Exception erro)
            {
                return BadRequest(erro.Message);
            }
            
        }
        [HttpPut("{id}")]
        public IActionResult Atulizar(Guid id, EquipeDTO equipe)
        {
            try
            {
                var novaEquipe = new Equipe
                {
                    Nome = equipe.Nome!,
                    Descricao = equipe.Descricao!
                };
                _equipeRepository.Atualizar(id, novaEquipe);
                return StatusCode(204);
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
                 _equipeRepository.Deletar(id);
                return StatusCode(204);
            }
            catch (Exception erro)
            {
                return BadRequest(erro.Message);
            }
            

        }
    }
}
