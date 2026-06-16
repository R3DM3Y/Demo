using System;
using System.Collections.Generic;
using Demo2.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo2.Context;

public partial class PostgresContext : DbContext
{
    public PostgresContext()
    {
    }

    public PostgresContext(DbContextOptions<PostgresContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Point> Points { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<Tovarorder> Tovarorders { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Database=postgres;Username=postgres;Password=123");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Categoryid).HasName("category_pkey");

            entity.ToTable("category");

            entity.Property(e => e.Categoryid).HasColumnName("categoryid");
            entity.Property(e => e.Categoryname).HasColumnName("categoryname");
        });

        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.HasKey(e => e.Manufacturerid).HasName("manufacturer_pkey");

            entity.ToTable("manufacturer");

            entity.Property(e => e.Manufacturerid).HasColumnName("manufacturerid");
            entity.Property(e => e.Manufacturername).HasColumnName("manufacturername");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Orderid).HasName("Order_pkey");

            entity.ToTable("Order");

            entity.Property(e => e.Orderid).HasColumnName("orderid");
            entity.Property(e => e.Code).HasColumnName("code");
            entity.Property(e => e.Deliverydate).HasColumnName("deliverydate");
            entity.Property(e => e.Orderdate).HasColumnName("orderdate");
            entity.Property(e => e.Pointid).HasColumnName("pointid");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Userid).HasColumnName("userid");

            entity.HasOne(d => d.Point).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Pointid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("Order_pointid_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("Order_userid_fkey");
        });

        modelBuilder.Entity<Point>(entity =>
        {
            entity.HasKey(e => e.Pointid).HasName("point_pkey");

            entity.ToTable("point");

            entity.Property(e => e.Pointid).HasColumnName("pointid");
            entity.Property(e => e.Pointaddress).HasColumnName("pointaddress");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Roleid).HasName("role_pkey");

            entity.ToTable("role");

            entity.Property(e => e.Roleid).HasColumnName("roleid");
            entity.Property(e => e.Rolename).HasColumnName("rolename");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.Supplierid).HasName("supplier_pkey");

            entity.ToTable("supplier");

            entity.Property(e => e.Supplierid).HasColumnName("supplierid");
            entity.Property(e => e.Suppliername).HasColumnName("suppliername");
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.Articul).HasName("tovar_pkey");

            entity.ToTable("tovar");

            entity.Property(e => e.Articul).HasColumnName("articul");
            entity.Property(e => e.Categoryid).HasColumnName("categoryid");
            entity.Property(e => e.Countinstock).HasColumnName("countinstock");
            entity.Property(e => e.Discount).HasColumnName("discount");
            entity.Property(e => e.Discription).HasColumnName("discription");
            entity.Property(e => e.Edinica).HasColumnName("edinica");
            entity.Property(e => e.Imagepath).HasColumnName("imagepath");
            entity.Property(e => e.Manufacturerid).HasColumnName("manufacturerid");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.Supplierid).HasColumnName("supplierid");
            entity.Property(e => e.Tovarid)
                .ValueGeneratedOnAdd()
                .HasColumnName("tovarid");
            entity.Property(e => e.Tovarname).HasColumnName("tovarname");

            entity.HasOne(d => d.Category).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.Categoryid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("tovar_categoryid_fkey");

            entity.HasOne(d => d.Manufacturer).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.Manufacturerid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("tovar_manufacturerid_fkey");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.Supplierid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("tovar_supplierid_fkey");
        });

        modelBuilder.Entity<Tovarorder>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tovarorder");

            entity.Property(e => e.Articul).HasColumnName("articul");
            entity.Property(e => e.Count).HasColumnName("count");
            entity.Property(e => e.Orderid).HasColumnName("orderid");

            entity.HasOne(d => d.ArticulNavigation).WithMany()
                .HasForeignKey(d => d.Articul)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("tovarorder_articul_fkey");

            entity.HasOne(d => d.Order).WithMany()
                .HasForeignKey(d => d.Orderid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("tovarorder_orderid_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Userid).HasName("User_pkey");

            entity.ToTable("User");

            entity.Property(e => e.Userid).HasColumnName("userid");
            entity.Property(e => e.Fullname).HasColumnName("fullname");
            entity.Property(e => e.Login).HasColumnName("login");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.Roleid).HasColumnName("roleid");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.Roleid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("User_roleid_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
