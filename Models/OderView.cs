using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
    public class OderView
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn tỉnh/thành")]
        public string Location { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn quận/huyện")]
        public string district { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phường/xã")]
        public string ward { get; set; }

        public string note { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn hình thức đặt hàng")]
        public int FormOder { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phương thức vận chuyển")]
        public int FormShipping { get; set; }

        public int PaymentVN { get; set; }
        public int Paymentmethod { get; set; }
    }
}