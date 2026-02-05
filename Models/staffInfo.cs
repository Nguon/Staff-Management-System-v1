using System;
using System.ComponentModel.DataAnnotations;

namespace StaffManagement.Models
{
	public class staffInfo
	{
        [Key]
        [StringLength(8)]
        public string StaffID { get; set; }

        [StringLength(100)]
        public string FullName { get; set; }

        public DateTime Birthday { get; set; }

        public int Gender { get; set; }
    }
}

