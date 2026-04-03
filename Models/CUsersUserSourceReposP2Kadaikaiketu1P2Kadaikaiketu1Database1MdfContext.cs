using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace P2_kadaikaiketu1.Models;

public partial class CUsersUserSourceReposP2Kadaikaiketu1P2Kadaikaiketu1Database1MdfContext : DbContext
{
    public CUsersUserSourceReposP2Kadaikaiketu1P2Kadaikaiketu1Database1MdfContext()
    {
    }

    public CUsersUserSourceReposP2Kadaikaiketu1P2Kadaikaiketu1Database1MdfContext(DbContextOptions<CUsersUserSourceReposP2Kadaikaiketu1P2Kadaikaiketu1Database1MdfContext> options)
        : base(options)
    {
    }

    public virtual DbSet<KakeiboTable> KakeiboTables { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\USER\\source\\repos\\P2_kadaikaiketu1\\P2_kadaikaiketu1\\Database1.mdf;Integrated Security=True;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<KakeiboTable>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__KakeiboT__3214EC079B8A0718");

            entity.ToTable("KakeiboTable");

            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.Memo).HasMaxLength(50);
            entity.Property(e => e.Date).HasMaxLength(10);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
