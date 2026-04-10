using System;
using System.Collections.Generic;
using System.Text;

namespace Application.PolicyClaims.Dtos
{
    public class PolicyClaimListDto
    {
        public Guid Id { get; init; }
        public string PolicyNumber { get; init; } = null!;
        public string Title { get; init; } = null!;
        public string Status { get; init; } = null!;
        public DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
    }
}
