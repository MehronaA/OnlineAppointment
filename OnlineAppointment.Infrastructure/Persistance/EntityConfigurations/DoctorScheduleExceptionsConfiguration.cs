using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineAppointment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Infrastructure.Persistance.EntityConfigurations
{
    public class DoctorScheduleExceptionsConfiguration : IEntityTypeConfiguration<DoctorScheduleExceptions>
    {
        public void Configure(EntityTypeBuilder<DoctorScheduleExceptions> builder)
        {
            builder.ToTable("DoctorScheduleExceptions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.DoctorId).IsRequired();

            builder.Property(x => x.Date)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(x => x.Type)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(x => x.TimeFrom)
                .HasColumnType("time");

            builder.Property(x => x.TimeTo)
                .HasColumnType("time");

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasColumnType("timestamptz");

            builder.HasOne(x => x.Doctors)
                .WithMany(d => d.DoctorScheduleExceptions)
                .HasForeignKey(x => x.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.DoctorId, x.Date })
                .IsUnique();
        }
    }
}
