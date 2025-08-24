using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace ExpenceLog.Models
{
    public class AppUser : IdentityUser
    {
        public ICollection<Expense> Expenses { get; set; }
    }
}
