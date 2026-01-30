namespace OnlineAppointment.Domain.Entities
{
	public class DoctorSpecialties
	{
		public Guid DoctorId { get; set; }
		public int SpecialtyId { get; set; }

		public Doctors Doctors { get; set; } = null!;
		public Specialties Specialties { get; set; } = null!;
	}
}