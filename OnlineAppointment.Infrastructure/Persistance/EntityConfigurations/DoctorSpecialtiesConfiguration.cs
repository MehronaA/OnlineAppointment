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
    public class DoctorSpecialtiesConfiguration : IEntityTypeConfiguration<DoctorSpecialties>
    {
        public void Configure(EntityTypeBuilder<DoctorSpecialties> builder)
        {
            builder.ToTable("DoctorSpecialties");

            builder.HasKey(x => new { x.DoctorId, x.SpecialtyId });

            builder.Property(x => x.DoctorId)
                .IsRequired();

            builder.Property(x => x.SpecialtyId)
                .IsRequired();

            builder.HasOne(x => x.Doctors)
                .WithMany(d => d.DoctorSpecialties)
                .HasForeignKey(x => x.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Specialties)
                .WithMany(s => s.DoctorSpecialties)
                .HasForeignKey(x => x.SpecialtyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.SpecialtyId);
        }
    }
}
