using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Repository
{
    public class SqlConnectionFactory
    {

        private readonly string _connectionString;

        public SqlConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration["Sql:ConnectionString"]
                ?? throw new InvalidOperationException("Sql:ConnectionString no configurado");
        }

        public SqlConnection Create() => new SqlConnection(_connectionString);

    }
}
