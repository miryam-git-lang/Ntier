using NtierApp.Core.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NtierApp.Core.Models
{
    public class Author : AuditableEntity
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public List<Books> Books { get; set; } = new List<Books>();

    }
}
