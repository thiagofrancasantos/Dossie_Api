using ApiDossie.Data;
using ApiDossie.Models.Domain;
using ApiDossie.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiDossie.Repositories.Implementation
{
    public class FuncionarioRepository : IFuncionarioRepository
    {
        private readonly ApplicationDbContext dbContext;

        public FuncionarioRepository(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Funcionario> CreateAsync(Funcionario funcionario)
        {
            try
            {
                await dbContext.Funcionarios.AddAsync(funcionario);
                await dbContext.SaveChangesAsync();
                return funcionario;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao criar funcionário: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<Funcionario>> GetAllAsync()
        {
            try
            {
                return await dbContext.Funcionarios.ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao buscar todos os funcionários: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<Funcionario>> GetAllAtivosAsync()
        {
            try
            {
                return await dbContext.Funcionarios
                    .Where(f => f.Status == StatusFuncionario.Ativo)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao buscar funcionários ativos: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<Funcionario>> GetAllInativosAsync()
        {
            try
            {
                return await dbContext.Funcionarios
                    .Where(f => f.Status == StatusFuncionario.Inativo)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao buscar funcionários inativos: {ex.Message}");
                throw;
            }
        }

        public async Task<IEnumerable<Funcionario>> GetAllSuspensosAsync()
        {
            try
            {
                return await dbContext.Funcionarios
                    .Where(f => f.Status == StatusFuncionario.Suspenso)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao buscar funcionários suspensos: {ex.Message}");
                throw;
            }
        }

        public async Task<Funcionario?> GetByIdAsync(Guid id)
        {
            try
            {
                return await dbContext.Funcionarios
                    .Include(f => f.Documentos)
                    .FirstOrDefaultAsync(f => f.FuncionarioId == id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao buscar funcionário por ID: {ex.Message}");
                throw;
            }
        }

        public async Task<Funcionario?> UpdateAsync(Guid id, Funcionario funcionario)
        {
            try
            {
                var existingFuncionario = await dbContext.Funcionarios
                    .Include(f => f.Documentos)
                    .FirstOrDefaultAsync(f => f.FuncionarioId == id);
                if (existingFuncionario == null)
                {
                    return null;
                }
                // Atualiza os campos do funcionário
                existingFuncionario.Nome = funcionario.Nome;
                existingFuncionario.Matricula = funcionario.Matricula;
                existingFuncionario.Telefone = funcionario.Telefone;
                existingFuncionario.Status = funcionario.Status;
                // Atualiza os documentos (mantém os existentes, se não forem enviados novos)
                if (funcionario.Documentos != null)
                {
                    existingFuncionario.Documentos = funcionario.Documentos;
                }
                await dbContext.SaveChangesAsync();
                return existingFuncionario;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao atualizar funcionário: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                var funcionario = await dbContext.Funcionarios
                    .Include(f => f.Documentos)
                    .FirstOrDefaultAsync(f => f.FuncionarioId == id);
                if (funcionario == null)
                {
                    return false;
                }
                dbContext.Funcionarios.Remove(funcionario);
                await dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao deletar funcionário: {ex.Message}");
                throw;
            }
        }
    }
}