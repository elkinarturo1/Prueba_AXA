using Dapper;
using Domain.Interfaces.Repositories;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Infrastructure.Repository.PolicyClaims
{
    public class PolicyClaimsRepository : IPolicyClaimRepository
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public PolicyClaimsRepository(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<PolicyClaimListDto>> GetAllAsync()
        {
            using SqlConnection connection = _connectionFactory.Create();

            return await connection.QueryAsync(
                "PolicyClaims_List",
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
