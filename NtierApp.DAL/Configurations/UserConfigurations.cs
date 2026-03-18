

using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NtierApp.Core.Models;

namespace NtierApp.DAL.Configurations
{
	public class UserConfigurations : IEntityTypeConfiguration<User>
	{
		public void Configure(EntityTypeBuilder<User> builder)
		{
			builder.ToTable("Users");
			builder.HasKey(x => x.Id);
			builder.Property(x => x.Id).HasDefaultValueSql("NEWSEQUENTIALID");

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
