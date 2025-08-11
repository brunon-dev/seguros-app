using E = Domain.Entities;
using N = Domain.Enums;

namespace Application.Proposta.DTOs
{
    public class PropostaDTO
    {
        public int Id { get; set; }
        public string NomeCliente { get; set; }
        public string EnderecoCliente { get; set; }
        public string Cobertura { get; set; }
        public N.StatusProposta StatusProposta { get; set; }

        public static E.Proposta MapToEntity(PropostaDTO dto)
        {
            return new E.Proposta
            {
                Id = dto.Id,
                NomeCliente = dto.NomeCliente,
                EnderecoCliente = dto.EnderecoCliente,
                Cobertura = dto.Cobertura,
                Status = dto.StatusProposta
            };
        }
    }
}
