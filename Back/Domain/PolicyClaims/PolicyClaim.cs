using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.PolicyClaims
{
    public class PolicyClaim
    {
        public long Id { get; set; }
        public string PolicyNumber { get; set; } = null!;
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
