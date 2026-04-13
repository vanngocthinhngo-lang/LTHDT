using QuanLyKhoaHoc.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhoaHoc.Models
{
    public class Enrollment
    {
        [Key]
        public int Id { get; set; }

        // FK Student
        public int StudentId { get; set; }
        public Student Student { get; set; }

        // FK Course
        public int CourseId { get; set; }
        public Course Course { get; set; }
    }
}