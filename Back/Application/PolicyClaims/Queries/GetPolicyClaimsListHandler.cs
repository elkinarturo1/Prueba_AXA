using Application.PolicyClaims.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Application.PolicyClaims.Queries
{
    public class GetPolicyClaimsListHandler : IRequestHandler<GetPolicyClaimsListQuery, IReadOnlyList<PolicyClaimListDto>>
    {
        private readonly IDbConnection _connection;

        public GetPolicyClaimsListHandler(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IReadOnlyList<PolicyClaimListDto>> Handle(
            GetPolicyClaimsListQuery request,
            CancellationToken cancellationToken)
        {
            var result = await _connection.QueryAsync<PolicyClaimListDto>(
                "dbo.PolicyClaims_List",
                commandType: CommandType.StoredProcedure);

            return result.AsList();
        }
    }
}
