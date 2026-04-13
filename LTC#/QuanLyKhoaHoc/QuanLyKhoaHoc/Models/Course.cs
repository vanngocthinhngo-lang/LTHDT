using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLyKhoaHoc.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string TenKhoaHoc { get; set; }

        public int SoTinChi { get; set; }

        // Quan hệ
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}