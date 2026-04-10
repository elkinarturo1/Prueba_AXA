using Application.PolicyClaims.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PolicyClaims.Queries
{
    public record class GetPolicyClaimsListQuery : IRequest<IReadOnlyList<PolicyClaimListDto>>;
    
}
