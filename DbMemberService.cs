namespace App.Core.Models
{
    public enum MemberType
    {
        Student,
        Faculty,
        Public
    }

    public class Member
    {
        public string Id           { get; set; } = "";
        public string FullName     { get; set; } = "";
        public string Email        { get; set; } = "";
        public string Phone        { get; set; } = "";
        public MemberType MemberType { get; set; } = MemberType.Student;
        public DateTime JoinedOn   { get; set; } = DateTime.Now;
        public bool IsActive       { get; set; } = true;

        public string StatusDisplay => IsActive ? "Active" : "Inactive";
    }
}
