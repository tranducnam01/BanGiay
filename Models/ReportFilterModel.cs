using System;
using System.ComponentModel.DataAnnotations;

namespace ProjectBanHang.Models
{
    public class ReportFilterModel
    {
        [Display(Name = "Từ ngày")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [Display(Name = "Đến ngày")]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        [Display(Name = "Lọc theo")]
        public string TimeFilter { get; set; } = "all"; // all, day, week, month
    }
}