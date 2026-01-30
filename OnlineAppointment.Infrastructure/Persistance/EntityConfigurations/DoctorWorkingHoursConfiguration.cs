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
    public class DoctorWorkingHoursConfiguration : IEntityTypeConfiguration<DoctorWorkingHours>
    {
        public void Configure(EntityTypeBuilder<DoctorWorkingHours> builder)
    {
        builder.ToTable("DoctorWorkingHours");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DoctorId).IsRequired();

        builder.Property(x => x.DayOfWeek)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.TimeFrom)
            .IsRequired()
            .HasColumnType("time");

        builder.Property(x => x.TimeTo)
            .IsRequired()
            .HasColumnType("time");

        builder.Property(x=>x.BreakTimeFrom)
                .IsRequired()
                .HasColumnType("time");

        builder.Property(x=>x.BreakTimeTo)
                .IsRequired()
                .HasColumnType("time");

        builder.Property(x => x.SlotMinutes).IsRequired();
        builder.Property(x => x.IsActive).IsRequired();

        builder.Property(x => x.CreatedAt) 
            .IsRequired()
            .HasColumnType("timestamptz");

        builder.HasOne(x => x.Doctors)
            .WithMany(d => d.DoctorWorkingHours)
            .HasForeignKey(x => x.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.DoctorId, x.DayOfWeek })
            .IsUnique();
    }
}
}
