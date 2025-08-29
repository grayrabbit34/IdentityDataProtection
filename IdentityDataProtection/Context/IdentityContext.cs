using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using IdentityDataProtection.Entities;
using Microsoft.EntityFrameworkCore.Internal;

namespace IdentityDataProtection.Context
{
    public class IdentityContext : IdentityDbContext<IdentityUser>
    {
        public IdentityContext(DbContextOptions<IdentityContext> options) : base(options)
        {

        }
        public DbSet<UserEntity> Users { get; set; }
    }
}

