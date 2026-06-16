using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferObjects
{
    public class BankaccountDTO
    {
        public int Id { get; set; }
        public int ownerId { get; set; }
        public float balance { get; set; }
        public string type { get; set; }
    }
}
