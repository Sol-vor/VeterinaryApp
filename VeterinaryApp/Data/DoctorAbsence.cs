namespace VeterinaryApp.Data
{
    public class DoctorAbsence
    {
        public int DoctorAbsenceId { get; set; }

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public DateTime StartDate { get; set; }   // начало отпуска/больничного
        public DateTime EndDate { get; set; }     // конец (включительно)

        public string Reason { get; set; } = "";  // "Отпуск", "Больничный", "Отгул"
    }
}
