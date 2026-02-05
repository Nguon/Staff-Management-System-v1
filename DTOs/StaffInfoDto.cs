using System;
namespace StaffManagement.DTOs
{
	public class StaffInfoDto
	{
        public string? StaffID { get; set; }
        public int? Gender { get; set; }
        public DateTime? BirthdayFrom { get; set; }
        public DateTime? BirthdayTo { get; set; }
    }
}

