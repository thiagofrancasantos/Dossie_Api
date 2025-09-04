namespace ApiDossie.Models.DTO
{
    public class CreateFuncionarioRequestDto
    {
        public string? Nome { get; set; }
        public string? Matricula { get; set; }
        public string? Telefone { get; set; }
        public string? Status { get; set; } 
        public List<IFormFile>? Arquivos { get; set; }
        public List<string>? Categorias { get; set; }
    }
}