using System.ComponentModel.DataAnnotations;

namespace MUNAdmin.Models.LoginModels
{
    public class AdminLoginModel
    {
        [Required]
        [Display(Name = "Admin Username")]
        public required string AdminUsername { get; set; }

        [Required]
        [Display(Name = "Admin Password")]
        public required string AdminPassword { get; set; }
    }
}
