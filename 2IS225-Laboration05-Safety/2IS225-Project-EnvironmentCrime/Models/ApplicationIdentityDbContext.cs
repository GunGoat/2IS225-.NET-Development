using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace _2IS225_Project_EnvironmentCrime.Models;

public class ApplicationIdentityDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationIdentityDbContext(DbContextOptions options) : base(options)
    {
    }

    protected ApplicationIdentityDbContext()
    {
    }
}
