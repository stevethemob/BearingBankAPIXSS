using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferObjects
{
    public class RefreshTokenDto
    {
        public int Id { get; set; }
        public string TokenHash { get; set; } = null!;
        public int UserId { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsRevoked { get; set; }
        public string CreatedByIp { get; set; } = null!;
    }
}
