using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLyKhoaHoc.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string MaSV { get; set; }

        [Required]
        public string TenSV { get; set; }

        // Quan hệ
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}