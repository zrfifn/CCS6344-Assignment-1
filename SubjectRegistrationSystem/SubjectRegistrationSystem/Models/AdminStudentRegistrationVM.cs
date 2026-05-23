namespace SubjectRegistrationSystem.Models
{
    public class AdminStudentRegistrationVM
    {
        public string FullName { get; set; }
        public string MatricNo { get; set; }
        public string PhoneNumber { get; set; }
        public string SubjectCode { get; set; }
        public string SubjectName { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}
