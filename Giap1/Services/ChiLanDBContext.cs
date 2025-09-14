using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Giap1.Services
{
    public class ChiLanDBContext : IdentityDbContext
    {
        public ChiLanDBContext(DbContextOptions options) : base(options) 
        {

        }

    }

}
