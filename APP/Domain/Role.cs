using CORE.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.Domain
{
    public class Role : Record
    {
        [Required, StringLength(20)]
        public string Name { get; set; }
        public List<UserRole> UserRoles { get; set; } = new();
    }
}
