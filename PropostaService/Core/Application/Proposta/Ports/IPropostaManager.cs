using Application.Proposta.Requests;
using Application.Proposta.Responses;

namespace Application.Proposta.Ports
{
    public interface IPropostaManager
    {
        Task<PropostaResponse> InsertProposta(InsertPropostaRequest request);
    }
}
