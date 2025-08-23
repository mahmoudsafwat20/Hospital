namespace Hospital.Models
{
    public class BookDoctor
    {
        public int Id { get; set; }
        public string? DoctorName { get; set; }
        public string? PatientName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public Doctor Doctor { get; set; } = null!;
        public int DoctorId { get; set; }

    }
}
