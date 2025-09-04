using ApiDossie.Data;
using ApiDossie.Models.Domain;
using ApiDossie.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http; // Adicionado para IHttpContextAccessor

namespace ApiDossie.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FuncionariosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly IHttpContextAccessor _httpContextAccessor; // Adicionado para acessar o contexto HTTP

        public FuncionariosController(ApplicationDbContext context, IWebHostEnvironment environment, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _environment = environment;
            _httpContextAccessor = httpContextAccessor; // Inicializar o IHttpContextAccessor
        }

        // GET api/funcionarios
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var funcionarios = await _context.Funcionarios
                .Include(f => f.Documentos)
                .ToListAsync();
            var dto = funcionarios.Select(f => MapToDto(f));
            return Ok(dto);
        }

        // GET api/funcionarios/ativos
        [HttpGet("ativos")]
        public async Task<IActionResult> GetAtivos()
        {
            var funcionarios = await _context.Funcionarios
                .Include(f => f.Documentos)
                .Where(f => f.Status == StatusFuncionario.Ativo)
                .ToListAsync();
            var dto = funcionarios.Select(f => MapToDto(f));
            return Ok(dto);
        }

        // GET api/funcionarios/inativos
        [HttpGet("inativos")]
        public async Task<IActionResult> GetInativos()
        {
            var funcionarios = await _context.Funcionarios
                .Include(f => f.Documentos)
                .Where(f => f.Status == StatusFuncionario.Inativo)
                .ToListAsync();
            var dto = funcionarios.Select(f => MapToDto(f));
            return Ok(dto);
        }

        // GET api/funcionarios/suspensos
        [HttpGet("suspensos")]
        public async Task<IActionResult> GetSuspensos()
        {
            var funcionarios = await _context.Funcionarios
                .Include(f => f.Documentos)
                .Where(f => f.Status == StatusFuncionario.Suspenso)
                .ToListAsync();
            var dto = funcionarios.Select(f => MapToDto(f));
            return Ok(dto);
        }

        // GET api/funcionarios/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var funcionario = await _context.Funcionarios
                .Include(f => f.Documentos)
                .FirstOrDefaultAsync(f => f.FuncionarioId == id);
            if (funcionario == null) return NotFound();
            return Ok(MapToDto(funcionario));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateFuncionarioRequestDto request)
        {
            // Logar o conteúdo bruto do FormData
            Console.WriteLine("Conteúdo bruto do FormData:");
            foreach (var key in Request.Form.Keys)
            {
                Console.WriteLine($"FormData key: {key}, value: {Request.Form[key]}");
            }
            foreach (var file in Request.Form.Files)
            {
                Console.WriteLine($"FormData file: {file.Name}, filename: {file.FileName}");
            }

            // Logar todos os dados recebidos
            Console.WriteLine($"Dados recebidos: Nome={request.Nome}, Matricula={request.Matricula}, Telefone={request.Telefone}, Status={request.Status}");
            Console.WriteLine($"Arquivos recebidos: {(request.Arquivos != null ? request.Arquivos.Count : 0)}");
            Console.WriteLine($"Categorias recebidas: {(request.Categorias != null ? string.Join(", ", request.Categorias) : "Nenhuma")}");

            // Validar campos obrigatórios
            if (string.IsNullOrEmpty(request.Nome) || string.IsNullOrEmpty(request.Matricula) ||
                string.IsNullOrEmpty(request.Telefone) || string.IsNullOrEmpty(request.Status))
            {
                var mensagem = "Todos os campos (Nome, Matrícula, Telefone, Status) são obrigatórios.";
                Console.WriteLine(mensagem);
                return BadRequest(new { message = mensagem });
            }

            // Validar status
            if (!Enum.TryParse<StatusFuncionario>(request.Status, true, out var status))
            {
                var mensagem = $"Status inválido: '{request.Status}'. Valores válidos: Ativo, Inativo, Suspenso";
                Console.WriteLine(mensagem);
                return BadRequest(new { message = mensagem });
            }

            var funcionario = new Funcionario
            {
                FuncionarioId = Guid.NewGuid(),
                Nome = request.Nome,
                Matricula = request.Matricula,
                Telefone = request.Telefone,
                Status = status,
                Documentos = new List<Documento>()
            };

            if (request.Arquivos != null && request.Categorias != null)
            {
                if (request.Arquivos.Count != request.Categorias.Count)
                {
                    var mensagem = $"O número de arquivos ({request.Arquivos.Count}) e categorias ({request.Categorias.Count}) não coincide.";
                    Console.WriteLine(mensagem);
                    return BadRequest(new { message = mensagem });
                }

                var baseUrl = $"{Request.Scheme}://{Request.Host}"; // Obtém a URL base (ex.: http://localhost:5261)
                for (int i = 0; i < request.Arquivos.Count; i++)
                {
                    var file = request.Arquivos[i];
                    var categoriaStr = request.Categorias[i]?.Trim();
                    Console.WriteLine($"Processando documento {i}: Arquivo={file.FileName}, Categoria={categoriaStr}");

                    // Validar categoria
                    if (string.IsNullOrEmpty(categoriaStr))
                    {
                        var mensagem = "Categoria não pode ser vazia.";
                        Console.WriteLine(mensagem);
                        return BadRequest(new { message = mensagem });
                    }

                    // Tentar parsear a categoria
                    if (!Enum.TryParse<CategoriaDocumento>(categoriaStr, true, out var categoria))
                    {
                        var mensagem = $"Categoria inválida: '{categoriaStr}'. Valores válidos: Treinamento, Integracao, Historico";
                        Console.WriteLine(mensagem);
                        return BadRequest(new { message = mensagem });
                    }

                    Console.WriteLine($"Categoria parseada: {categoria} (Valor numérico: {(int)categoria})");

                    var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                    var rootPath = _environment.WebRootPath ?? Directory.GetCurrentDirectory();
                    var filesPath = Path.Combine(rootPath, "Files");
                    if (!Directory.Exists(filesPath))
                        Directory.CreateDirectory(filesPath);

                    var filePath = Path.Combine(filesPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                        await file.CopyToAsync(stream);

                    var documento = new Documento
                    {
                        DocumentoId = Guid.NewGuid(),
                        NomeArquivo = file.FileName,
                        ExtensaoArquivo = Path.GetExtension(file.FileName),
                        Url = $"{baseUrl}/Files/{fileName}", // Salvar URL absoluta
                        Categorias = categoria,
                        FuncionarioId = funcionario.FuncionarioId
                    };

                    funcionario.Documentos.Add(documento);
                    Console.WriteLine($"Documento adicionado: {documento.NomeArquivo}, Categoria={documento.Categorias}, Url={documento.Url}");
                }
            }

            _context.Funcionarios.Add(funcionario);
            try
            {
                await _context.SaveChangesAsync();
                Console.WriteLine($"Funcionário e {funcionario.Documentos.Count} documentos salvos com sucesso no banco.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao salvar no banco: {ex.Message}");
                return StatusCode(500, new { message = "Erro ao salvar funcionário no banco de dados.", error = ex.Message });
            }

            var funcionarioDto = MapToDto(funcionario);
            Console.WriteLine($"Retornando DTO com {funcionarioDto.Documentos.Count} documentos.");
            return Ok(new { message = "Funcionário criado com sucesso", funcionario = funcionarioDto });
        }

        // PUT api/funcionarios/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromForm] UpdateFuncionarioRequestDto request)
        {
            var funcionario = await _context.Funcionarios
                .Include(f => f.Documentos)
                .FirstOrDefaultAsync(f => f.FuncionarioId == id);
            if (funcionario == null) return NotFound();

            funcionario.Nome = request.Nome ?? funcionario.Nome;
            funcionario.Matricula = request.Matricula ?? funcionario.Matricula;
            funcionario.Telefone = request.Telefone ?? funcionario.Telefone;
            if (!string.IsNullOrEmpty(request.Status) && Enum.TryParse<StatusFuncionario>(request.Status, out var status))
                funcionario.Status = status;

            // Remover documentos selecionados
            if (request.DocumentoIds != null && request.DocumentoIds.Any())
            {
                var docsToRemove = funcionario.Documentos
                    .Where(d => request.DocumentoIds.Contains(d.DocumentoId.ToString()))
                    .ToList();
                _context.Documentos.RemoveRange(docsToRemove);
            }

            // Adicionar novos arquivos
            if (request.Arquivos != null)
            {
                var baseUrl = $"{Request.Scheme}://{Request.Host}"; // Obtém a URL base
                foreach (var file in request.Arquivos)
                {
                    var fileName = $"{Guid.NewGuid()}_{file.FileName}";
                    var rootPath = _environment.WebRootPath ?? Directory.GetCurrentDirectory();
                    var filesPath = Path.Combine(rootPath, "Files");
                    if (!Directory.Exists(filesPath))
                        Directory.CreateDirectory(filesPath);

                    var filePath = Path.Combine(filesPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                        await file.CopyToAsync(stream);

                    funcionario.Documentos.Add(new Documento
                    {
                        DocumentoId = Guid.NewGuid(),
                        NomeArquivo = file.FileName,
                        ExtensaoArquivo = Path.GetExtension(file.FileName),
                        Url = $"{baseUrl}/Files/{fileName}", // Salvar URL absoluta
                        Categorias = Enum.TryParse<CategoriaDocumento>(request.Categorias?.FirstOrDefault(), true, out var categoria) ? categoria : CategoriaDocumento.Treinamento // Usar categoria padrão se não fornecida
                    });
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Funcionário atualizado com sucesso" });
        }

        // DELETE api/funcionarios/{id}
        [HttpDelete("{id:Guid}")]
        public async Task<IActionResult> DeleteFuncionario([FromRoute] Guid id)
        {
            var funcionario = await _context.Funcionarios
                .Include(f => f.Documentos)
                .FirstOrDefaultAsync(f => f.FuncionarioId == id);
            if (funcionario == null)
                return NotFound($"Funcionário com ID {id} não encontrado.");

            _context.Documentos.RemoveRange(funcionario.Documentos);
            _context.Funcionarios.Remove(funcionario);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Funcionário deletado com sucesso." });
        }

        private FuncionarioDto MapToDto(Funcionario f)
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}"; // Obtém a URL base
            return new FuncionarioDto
            {
                FuncionarioId = f.FuncionarioId,
                Nome = f.Nome,
                Matricula = f.Matricula,
                Telefone = f.Telefone,
                Status = f.Status.ToString(),
                Documentos = f.Documentos.Select(d => new DocumentoDto
                {
                    DocumentoId = d.DocumentoId,
                    NomeArquivo = d.NomeArquivo,
                    Url = d.Url.StartsWith("http") ? d.Url : $"{baseUrl}{d.Url}", // Garantir URL absoluta
                    Categorias = d.Categorias.ToString()
                }).ToList()
            };
        }
    }
}