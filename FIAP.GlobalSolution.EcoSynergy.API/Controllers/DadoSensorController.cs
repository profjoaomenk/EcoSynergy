using FIAP.GlobalSolution.EcoSynergy.Application.Dtos;
using FIAP.GlobalSolution.EcoSynergy.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace FIAP.GlobalSolution.EcoSynergy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DadoSensorController : ControllerBase
    {

        private readonly IDadoSensorService _service;

        public DadoSensorController(IDadoSensorService service)
        {
            _service = service;
        }

        /// <summary>
        /// Metodo para obter os dados de todos os sensores
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Produces<IEnumerable<DadoSensorDTO>>]
        public IActionResult Get()
        {
            var objModel = _service.ObterTodos();

            if (objModel is not null)
                return Ok(objModel);

            return BadRequest("Não foi possivel obter os dados desejados");
        }

        /// <summary>
        /// Método para obter os dados de um sensor específico por seu id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        [Produces<DadoSensorDTO>]
        public IActionResult GetPorId(int id)
        {
            var objModel = _service.ObterPorId(id);

            if (objModel is not null)
                return Ok(objModel);

            return BadRequest("Não foi possivel obter os dados desejados");
        }

        /// <summary>
        /// Método para adicionar novo sensor e seus dados
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [Produces<DadoSensorDTO>]
        public IActionResult Post([FromBody] DadoSensorDTO entity)
        {
            try
            {
                var objModel = _service.Inserir(entity);

                if (objModel)
                    return Ok(objModel);

                return BadRequest("Não foi possivel salvar os dados fornecidos");
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Error = ex.Message,
                    status = HttpStatusCode.BadRequest,
                });
            }
        }

        /// <summary>
        /// Método para alterar os dados de um sensor existente.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        [Produces<DadoSensorDTO>]
        public IActionResult Put(int id, [FromBody] DadoSensorDTO entity)
        {
            try
            {
                var objModel = _service.Atualizar(id, entity);

                if (objModel)
                    return Ok(objModel);

                return BadRequest("Não foi possivel salvar os dados fornecidos");
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Error = ex.Message,
                    status = HttpStatusCode.BadRequest,
                });
            }
        }

        // Método para excluir um sensor e seus dados
        [HttpDelete("{id}")]
        [Produces<DadoSensorDTO>]
        public IActionResult Delete(int id)
        {
            var objModel = _service.Deletar(id);

            if (objModel)
                return Ok(objModel);

            return BadRequest("Não foi possivel deletar os dados desejados");
        }
    }
}

