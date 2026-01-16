using Dapper;
using ProjetoEstadosIBGE.Domain.Aggregates.Estados;
using ProjetoEstadosIBGE.Domain.Interfaces;
using ProjetoEstadosIBGE.Infra.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoEstadosIBGE.Infra.Repositories
{
    public class UfWriteRepository : IUfWriteRepository
    {
        private readonly DapperContext _context;

        public UfWriteRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task AdicionarUFAsync(Uf uf)
        {
            var sql = @"INSERT INTO UFs (Id, Nome, Sigla, RegiaoId, RegiaoNome, RegiaoSigla)
                        VALUES (@Id, @Nome, @Sigla, @RegiaoId, @RegiaoNome, @RegiaoSigla)";

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(sql, new
            {
                uf.Id,
                uf.Nome,
                uf.Sigla,
                RegiaoId = uf.Regiao.Id,
                RegiaoNome = uf.Regiao.Nome,
                RegiaoSigla = uf.Regiao.Sigla
            });
        }
    }
}
