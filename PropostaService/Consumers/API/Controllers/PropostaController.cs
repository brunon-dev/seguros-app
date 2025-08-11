using Application;
using Application.Proposta.DTOs;
using Application.Proposta.Ports;
using Application.Proposta.Requests;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    public class PropostaController : Controller
    {
        private readonly IPropostaManager _propostaManager;

        public PropostaController(IPropostaManager propostaManager)
        {
            _propostaManager = propostaManager;
        }

        public async Task<ActionResult<PropostaDTO>> Post(PropostaDTO proposta)
        {
            var request = new InsertPropostaRequest
            {
                Data = proposta
            };

            var res = await _propostaManager.InsertProposta(request);

            if (res.Success) return Created("", res.Data);

            if (res.ErrorCode == ErrorCodes.COULDNOT_STORE_DATE)
            {
                return BadRequest(res);
            }

            return BadRequest(500);
        }
    }
}
