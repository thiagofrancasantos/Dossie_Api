namespace ApiDossie.Models.DTO
{
    public class FuncionarioDto
    {
        public Guid FuncionarioId { get; set; }
        public string? Nome { get; set; }
        public string? Matricula { get; set; }
        public string? Telefone { get; set; }
        public string? Status { get; set; } // Armazena como string para compatibilidade com a resposta da API
        public List<DocumentoDto>? Documentos { get; set; }
    }
}