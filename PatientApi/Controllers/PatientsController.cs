using Microsoft.AspNetCore.Mvc;
using PatientApi.Models;
using PatientApi.Services;
using System.Collections.Generic;
using System.Linq;

namespace PatientApi.Controllers
{
    /// <summary>
    /// Gerenciamento de Pacientes e Telefones
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        /// <summary>
        /// Busca pacientes a partir do nome e sexo.
        /// </summary>
        /// <param name="name">Parte do nome do paciente.</param>
        /// <param name="gender">Sexo do paciente (ex: Masculino, Feminino).</param>
        /// <returns>Lista de pacientes encontrados.</returns>
        /// <response code="200">Retorna a lista de pacientes (pode ser vazia).</response>
        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<Patient>> Search([FromQuery] string? name, [FromQuery] string? gender)
        {
            var results = _patientService.SearchPatients(name, gender);
            return Ok(results);
        }

        /// <summary>
        /// Busca os telefones de um paciente específico pelo ID.
        /// </summary>
        /// <param name="id">ID único do paciente.</param>
        /// <returns>Lista de números de telefone.</returns>
        /// <response code="200">Retorna os telefones do paciente.</response>
        /// <response code="404">Se o paciente não for encontrado ou não tiver telefones.</response>
        [HttpGet("{id}/phones")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<string>> GetPhones(int id)
        {
            var phones = _patientService.GetPatientPhones(id);
            if (phones == null || !phones.Any())
            {
                return NotFound(new { message = "Paciente não encontrado ou sem telefones cadastrados." });
            }
            return Ok(phones);
        }
    }
}
