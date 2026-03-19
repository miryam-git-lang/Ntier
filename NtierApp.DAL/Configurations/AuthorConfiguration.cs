using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NtierApp.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NtierApp.DAL.Configurations
{
    public class AuthorConfiguration : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.ToTable("Authors");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasDefaultValueSql("NEWSEQUENTIALID()");

            builder
                .Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(50);
            builder
                .HasIndex(d => d.Name)
                .IsUnique();

            builder
                .Property(d => d.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder
                .Property(d => d.Password)
                .IsRequired()
                .HasMaxLength(50);

            builder
                .Property(d => d.CreatedDate)
                .IsRequired()
                .HasDefaultValue(DateTime.Now);

        }
    }
}