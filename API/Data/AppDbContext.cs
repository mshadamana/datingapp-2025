using System;
using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data;


// public AppDbContext(DbContextOptions options) : base(options)
//     {
// old way of creating constructor
//     }
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<AppUser> Users { get; set; }
}
