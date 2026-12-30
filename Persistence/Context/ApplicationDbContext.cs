using Application.Features.Definition.Context;
using Domain.Entitys;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Context
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> option) : base(option)
        {

        }
        // DbSet ها
        public DbSet <Category> Categories  { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<RestaurantTable> RestaurantTables { get; set; }

        // پیاده‌سازی اینترفیس IApplicationDbContext
        public new DbSet<T> Set<T>() where T : class => base.Set<T>();
        public async Task<int> SaveChangesAsync() => await base.SaveChangesAsync();
        public new int SaveChanges() => base.SaveChanges();

       
    }
}
