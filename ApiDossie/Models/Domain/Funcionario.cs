using System;
using System.Collections.Generic;

namespace ApiDossie.Models.Domain
{
    public enum CategoriaDocumento
    {
        Treinamento,
        Integracao,
        Historico
    }

    public class Documento
    {
        public Guid DocumentoId { get; set; }
        public CategoriaDocumento Categorias { get; set; }
        public string NomeArquivo { get; set; }
        public string ExtensaoArquivo { get; set; }
        public string Url { get; set; }
        // FK
        public Guid FuncionarioId { get; set; }
        // Navegação
        public Funcionario Funcionario { get; set; }
    }

    public class Funcionario
    {
        public Guid FuncionarioId { get; set; }
        public string Nome { get; set; }
        public string Matricula { get; set; }
        public string Telefone { get; set; }
        public StatusFuncionario Status { get; set; }
        // Navegação
        public ICollection<Documento> Documentos { get; set; } = new List<Documento>();
    }

    public enum StatusFuncionario
    {
        Ativo,
        Inativo,
        Suspenso
    }
}
