using System.ComponentModel.DataAnnotations;
using UnitedEnergy.Entities;

namespace UnitedEnergy.ViewModels
{
    /// <summary>The message form on the contact page.</summary>
    public class ContactViewModel
    {
        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter your email.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email, like name@example.com.")]
        [StringLength(100)]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [StringLength(20)]
        public string Phone { get; set; }

        /// <summary>The city, with the area if they give it.</summary>
        [StringLength(100)]
        public string Suburb { get; set; }

        [Required(ErrorMessage = "Please tell us how we can help.")]
        [StringLength(2000)]
        public string Message { get; set; }

        public Contact ToContact()
        {
            return new Contact
            {
                Name = Name,
                Email = Email,
                Phone = Phone,
                Suburb = Suburb,
                Message = Message
            };
        }
    }
}
