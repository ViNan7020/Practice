using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Practice.Models;

namespace Practice.Data;

public partial class ShoesContext : DbContext
{
    public ShoesContext()
    {
    }

    public ShoesContext(DbContextOptions<ShoesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TCategory> TCategories { get; set; }

    public virtual DbSet<TFabricator> TFabricators { get; set; }

    public virtual DbSet<TOrder> TOrders { get; set; }

    public virtual DbSet<TOrderCompound> TOrderCompounds { get; set; }

    public virtual DbSet<TProduct> TProducts { get; set; }

    public virtual DbSet<TRole> TRoles { get; set; }

    public virtual DbSet<TSize> TSizes { get; set; }

    public virtual DbSet<TStockItem> TStockItems { get; set; }

    public virtual DbSet<TSubCategory> TSubCategories { get; set; }

    public virtual DbSet<TUser> TUsers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlite("Data Source= C:\\\\\\\\Users\\\\\\\\ViMaT\\\\\\\\source\\\\\\\\repos\\\\\\\\Practice\\\\\\\\Practice\\\\\\\\shoes.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TCategory>(entity =>
        {
            entity.HasKey(e => e.FCategoryId);

            entity.ToTable("T_Category");

            entity.Property(e => e.FCategoryId).HasColumnName("f_CategoryId");
            entity.Property(e => e.FCategoryTitle)
                .HasColumnType("VARCHAR(50)")
                .HasColumnName("f_CategoryTitle");
        });

        modelBuilder.Entity<TFabricator>(entity =>
        {
            entity.HasKey(e => e.FFabricatorId);

            entity.ToTable("T_Fabricator");

            entity.Property(e => e.FFabricatorId).HasColumnName("f_FabricatorId");
            entity.Property(e => e.FFabricatorTitle)
                .HasColumnType("VARCHAR(50)")
                .HasColumnName("f_FabricatorTitle");
        });

        modelBuilder.Entity<TOrder>(entity =>
        {
            entity.HasKey(e => e.FOrderId);

            entity.ToTable("T_Order");

            entity.HasIndex(e => e.FUserId, "idx_order_user");

            entity.Property(e => e.FOrderId).HasColumnName("f_OrderId");
            entity.Property(e => e.FOrderDate)
                .HasColumnType("DATE")
                .HasColumnName("f_OrderDate");
            entity.Property(e => e.FUserId).HasColumnName("f_UserId");

            entity.HasOne(d => d.FUser).WithMany(p => p.TOrders)
                .HasForeignKey(d => d.FUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TOrderCompound>(entity =>
        {
            entity.HasKey(e => e.FOrderCompoundId);

            entity.ToTable("T_OrderCompound");

            entity.HasIndex(e => e.FOrderId, "idx_ordercompound_order");

            entity.HasIndex(e => e.FStockItemId, "idx_ordercompound_stock");

            entity.Property(e => e.FOrderCompoundId).HasColumnName("f_OrderCompoundId");
            entity.Property(e => e.FOrderId).HasColumnName("f_OrderId");
            entity.Property(e => e.FStockItemId).HasColumnName("f_StockItemId");

            entity.HasOne(d => d.FOrder).WithMany(p => p.TOrderCompounds).HasForeignKey(d => d.FOrderId);

            entity.HasOne(d => d.FStockItem).WithMany(p => p.TOrderCompounds)
                .HasForeignKey(d => d.FStockItemId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TProduct>(entity =>
        {
            entity.HasKey(e => e.FProductId);

            entity.ToTable("T_Products");

            entity.HasIndex(e => e.FCategoryId, "idx_products_category");

            entity.HasIndex(e => e.FFabricatorId, "idx_products_fabricator");

            entity.HasIndex(e => e.FSubCategory, "idx_products_subcategory");

            entity.Property(e => e.FProductId).HasColumnName("f_ProductId");
            entity.Property(e => e.FCategoryId).HasColumnName("f_CategoryId");
            entity.Property(e => e.FFabricatorId).HasColumnName("f_FabricatorId");
            entity.Property(e => e.FProductCast)
                .HasColumnType("DECIMAL(20,0)")
                .HasColumnName("f_ProductCast");
            entity.Property(e => e.FProductCompound)
                .HasColumnType("VARCHAR(255)")
                .HasColumnName("f_ProductCompound");
            entity.Property(e => e.FProductDescription)
                .HasColumnType("VARCHAR(255)")
                .HasColumnName("f_ProductDescription");
            entity.Property(e => e.FProductImage)
                .HasColumnType("VARCHAR(255)")
                .HasColumnName("f_ProductImage");
            entity.Property(e => e.FProductTitle)
                .HasColumnType("VARCHAR(255)")
                .HasColumnName("f_ProductTitle");
            entity.Property(e => e.FSubCategory).HasColumnName("f_SubCategory");

            entity.HasOne(d => d.FCategory).WithMany(p => p.TProducts)
                .HasForeignKey(d => d.FCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.FFabricator).WithMany(p => p.TProducts)
                .HasForeignKey(d => d.FFabricatorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.FSubCategoryNavigation).WithMany(p => p.TProducts)
                .HasForeignKey(d => d.FSubCategory)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TRole>(entity =>
        {
            entity.HasKey(e => e.FRoleId);

            entity.ToTable("T_Roles");

            entity.Property(e => e.FRoleId).HasColumnName("f_RoleId");
            entity.Property(e => e.FRoleTitle)
                .HasColumnType("VARCHAR(50)")
                .HasColumnName("f_RoleTitle");
        });

        modelBuilder.Entity<TSize>(entity =>
        {
            entity.HasKey(e => e.FSizeId);

            entity.ToTable("T_Size");

            entity.Property(e => e.FSizeId).HasColumnName("f_SizeId");
            entity.Property(e => e.FSizeInstance).HasColumnName("f_SizeInstance");
        });

        modelBuilder.Entity<TStockItem>(entity =>
        {
            entity.HasKey(e => e.FStockItemId);

            entity.ToTable("T_StockItem");

            entity.HasIndex(e => e.FStockItemProductId, "idx_stockitem_product");

            entity.HasIndex(e => e.FStockItemSizeId, "idx_stockitem_size");

            entity.Property(e => e.FStockItemId).HasColumnName("f_StockItemId");
            entity.Property(e => e.FStockItemCount).HasColumnName("f_StockItemCount");
            entity.Property(e => e.FStockItemProductId).HasColumnName("f_StockItemProductId");
            entity.Property(e => e.FStockItemSizeId).HasColumnName("f_StockItemSizeId");

            entity.HasOne(d => d.FStockItemProduct).WithMany(p => p.TStockItems)
                .HasForeignKey(d => d.FStockItemProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.FStockItemSize).WithMany(p => p.TStockItems)
                .HasForeignKey(d => d.FStockItemSizeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TSubCategory>(entity =>
        {
            entity.HasKey(e => e.FSubCategoryId);

            entity.ToTable("T_SubCategory");

            entity.Property(e => e.FSubCategoryId).HasColumnName("f_SubCategoryId");
            entity.Property(e => e.FSubCategoryTitle)
                .HasColumnType("VARCHAR(50)")
                .HasColumnName("f_SubCategoryTitle");
        });

        modelBuilder.Entity<TUser>(entity =>
        {
            entity.HasKey(e => e.FUserId);

            entity.ToTable("T_User");

            entity.HasIndex(e => e.FRoleId, "idx_user_role");

            entity.Property(e => e.FUserId).HasColumnName("f_UserId");
            entity.Property(e => e.FFirstName)
                .HasColumnType("VARCHAR(25)")
                .HasColumnName("f_FirstName");
            entity.Property(e => e.FLastName)
                .HasDefaultValueSql("NULL")
                .HasColumnType("VARCHAR(25)")
                .HasColumnName("f_LastName");
            entity.Property(e => e.FLogin)
                .HasColumnType("VARCHAR(255)")
                .HasColumnName("f_Login");
            entity.Property(e => e.FRoleId).HasColumnName("f_RoleId");
            entity.Property(e => e.FSecondName)
                .HasColumnType("VARCHAR(25)")
                .HasColumnName("f_SecondName");

            entity.HasOne(d => d.FRole).WithMany(p => p.TUsers)
                .HasForeignKey(d => d.FRoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
