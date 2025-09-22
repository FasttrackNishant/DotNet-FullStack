using System;
using System.Collections.Generic;
using _04_Using_JWT.Model;
using Microsoft.EntityFrameworkCore;

namespace _04_Using_JWT.Models;

public partial class DbsetProductsContext : DbContext
{
    public DbsetProductsContext(DbContextOptions<DbsetProductsContext> options)
        : base(options){}

    public  DbSet<Product> Products1 { get; set; }

    public DbSet<User> Users { get; set; }

}
