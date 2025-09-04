namespace ApiDossie.Models.DTO
{
    public class UpdateFuncionarioRequestDto
    {
        public string? Nome { get; set; }
        public string? Matricula { get; set; }
        public string? Telefone { get; set; }
        public string? Status { get; set; } // Será convertido para StatusFuncionario
        public List<IFormFile>? Arquivos { get; set; }
        public List<string>? Categorias { get; set; }
        public List<string>? DocumentoIds { get; set; }
    }
}