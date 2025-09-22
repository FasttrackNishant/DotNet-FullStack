using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace _02_Web_API_Crud.Models
{
    public partial class DBSet_StudentsContext : DbContext
    {
        public DBSet_StudentsContext()
        {
        }

        public DBSet_StudentsContext(DbContextOptions<DBSet_StudentsContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Students1> Students1s { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {

           
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Students1>(entity =>
            {
                entity.ToTable("Students1");

                entity.Property(e => e.Id)
                    .ValueGeneratedNever()
                    .HasColumnName("id");

                entity.Property(e => e.Age).HasColumnName("age");

                entity.Property(e => e.Fathername)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("fathername");

                entity.Property(e => e.Standard)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("standard");

                entity.Property(e => e.Studentgender)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("studentgender");

                entity.Property(e => e.Studentname)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("studentname");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
