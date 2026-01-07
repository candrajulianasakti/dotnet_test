using System;
using API_test.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace API_test.Data;

// public class AppDBContext : DbContext //DBContext class extend DB
public class AppDBContext(DbContextOptions options) : DbContext(options) //DBContext class extend DB, user primary constructor
{
    public DbSet<AppUser> Users { get; set; }  //Users di set sebagai TableName, Entity AppUser diset as Users
    
}
