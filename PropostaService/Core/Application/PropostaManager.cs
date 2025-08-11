using Application.Proposta.DTOs;
using Application.Proposta.Ports;
using Application.Proposta.Requests;
using Application.Proposta.Responses;
using Domain.Ports;

namespace Application
{
    public class PropostaManager : IPropostaManager
    {
        private readonly IPropostaRepository _propostaRepository;
        public PropostaManager(IPropostaRepository propostaRepository)
        {
            _propostaRepository = propostaRepository;
        }

        public async Task<PropostaResponse> InsertProposta(InsertPropostaRequest request)
        {
            try
            {
                var proposta = PropostaDTO.MapToEntity(request.Data);

                request.Data.Id = await _propostaRepository.Insert(proposta);

                return new PropostaResponse
                {
                    Data = request.Data,
                    Success = true
                };
            }
            catch (Exception)
            {
                // TODO: gerar log em alguma ferramenta específica 

                return new PropostaResponse
                { 
                    Success = false,
                    ErrorCode = ErrorCodes.COULDNOT_STORE_DATE,
                    Message = "Ocorreu um erro ao tentar criar uma nova Proposta"
                };
            }
        }
    }
}
