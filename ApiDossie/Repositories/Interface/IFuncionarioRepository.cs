using ApiDossie.Models.Domain;

namespace ApiDossie.Repositories.Interface;

public interface IFuncionarioRepository
{
    Task<Funcionario> CreateAsync(Funcionario funcionario);
    Task<IEnumerable<Funcionario>> GetAllAsync();
    Task<IEnumerable<Funcionario>> GetAllAtivosAsync();
    Task<IEnumerable<Funcionario>> GetAllInativosAsync();
    Task<IEnumerable<Funcionario>> GetAllSuspensosAsync();
    Task<Funcionario?> GetByIdAsync(Guid id);
    Task<Funcionario?> UpdateAsync(Guid id, Funcionario funcionario);
    Task<bool> DeleteAsync(Guid id);
}