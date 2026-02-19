using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace StrikeBall.Core.Model;

public partial class StrikeballContext : DbContext
{
    public static StrikeballContext Instance { get; } = new();
    public static HttpClient HttpClient { get; } = new HttpClient();
    public StrikeballContext()
    {
    }

    public StrikeballContext(DbContextOptions<StrikeballContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cart> Carts { get; set; }

    public virtual DbSet<Cartitem> Cartitems { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Good> Goods { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=db;user=root;password=2314;database=strikeball", Microsoft.EntityFrameworkCore.ServerVersion.Parse("9.3.0-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(e => e.IdCart).HasName("PRIMARY");

            entity.ToTable("cart");

            entity.HasIndex(e => e.IdUser, "user_idx");

            entity.Property(e => e.IdCart).HasColumnName("id_cart");
            entity.Property(e => e.IdUser).HasColumnName("id_user");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Carts)
                .HasForeignKey(d => d.IdUser)
                .HasConstraintName("user");
        });

        modelBuilder.Entity<Cartitem>(entity =>
        {
            entity.HasKey(e => e.IdCartItem).HasName("PRIMARY");

            entity.ToTable("cartitem");

            entity.HasIndex(e => e.CartId, "cart_idx");

            entity.HasIndex(e => e.GoodId, "good_idx");

            entity.Property(e => e.IdCartItem).HasColumnName("id_CartItem");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.CartId).HasColumnName("cart_id");
            entity.Property(e => e.GoodId).HasColumnName("good_id");

            entity.HasOne(d => d.Cart).WithMany(p => p.Cartitems)
                .HasForeignKey(d => d.CartId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("cart");

            entity.HasOne(d => d.Good).WithMany(p => p.Cartitems)
                .HasForeignKey(d => d.GoodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("good");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.IdCategories).HasName("PRIMARY");

            entity.ToTable("categories");

            entity.Property(e => e.IdCategories).HasColumnName("id_categories");
            entity.Property(e => e.NameCategories)
                .HasMaxLength(45)
                .HasColumnName("name_categories");
        });

        modelBuilder.Entity<Good>(entity =>
        {
            entity.HasKey(e => e.IdGood).HasName("PRIMARY");

            entity.ToTable("good");

            entity.HasIndex(e => e.IdCategory, "cat_idx");

            entity.Property(e => e.IdGood).HasColumnName("id_good");
            entity.Property(e => e.Active)
                .HasDefaultValueSql("'0'")
                .HasColumnName("active");
            entity.Property(e => e.AmountOnStorage)
                .HasDefaultValueSql("'0'")
                .HasColumnName("amount_on_storage");
            entity.Property(e => e.DescriptionGood)
                .HasMaxLength(200)
                .HasColumnName("description_good");
            entity.Property(e => e.IdCategory).HasColumnName("id_category");
            entity.Property(e => e.ImageGood).HasColumnName("image_good");
            entity.Property(e => e.Material)
                .HasMaxLength(45)
                .HasColumnName("material");
            entity.Property(e => e.NameGood)
                .HasMaxLength(45)
                .HasColumnName("name_good");
            entity.Property(e => e.NameProdGood)
                .HasMaxLength(45)
                .HasColumnName("name_prod_good");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");

            entity.HasOne(d => d.IdCategoryNavigation).WithMany(p => p.Goods)
                .HasForeignKey(d => d.IdCategory)
                .HasConstraintName("cat");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.IdOrder).HasName("PRIMARY");

            entity.ToTable("order");

            entity.HasIndex(e => e.IdUser, "user__idx");

            entity.Property(e => e.IdOrder).HasColumnName("id_order");
            entity.Property(e => e.DateOrder).HasColumnName("date_order");
            entity.Property(e => e.IdUser).HasColumnName("id_user");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdUser)
                .HasConstraintName("id_user");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.IdorderItems).HasName("PRIMARY");

            entity.ToTable("order_items");

            entity.HasIndex(e => e.GoodId, "good_idx");

            entity.HasIndex(e => e.IdOrder, "orser_idx");

            entity.Property(e => e.IdorderItems).HasColumnName("idorder_items");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.GoodId).HasColumnName("good_id");
            entity.Property(e => e.GoodPrice)
                .HasPrecision(10, 2)
                .HasColumnName("good_price");
            entity.Property(e => e.IdOrder).HasColumnName("id_order");

            entity.HasOne(d => d.Good).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.GoodId)
                .HasConstraintName("good__");

            entity.HasOne(d => d.IdOrderNavigation).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.IdOrder)
                .HasConstraintName("orser");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUser).HasName("PRIMARY");

            entity.ToTable("user");

            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.Email)
                .HasMaxLength(45)
                .HasColumnName("email");
            entity.Property(e => e.Nickname)
                .HasMaxLength(45)
                .HasColumnName("nickname");
            entity.Property(e => e.Password)
                .HasMaxLength(200)
                .HasColumnName("password");
            entity.Property(e => e.Photo).HasColumnName("photo");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
