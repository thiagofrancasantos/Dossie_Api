public class DocumentoDto
{
    public Guid DocumentoId { get; set; }
    public string NomeArquivo { get; set; }
    public string Url { get; set; }
    public string Categorias { get; set; } // retorna string pro front
}
