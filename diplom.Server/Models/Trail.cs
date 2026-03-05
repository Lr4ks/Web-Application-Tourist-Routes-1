using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace diplomServer.Models
{
    public class Trail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TrailId { get; set; }  

        [Required]
        [StringLength(100, ErrorMessage = "Название маршрута не должно превышать 100 символов")]
        public string Name { get; set; }  

        [ForeignKey(nameof(User))] 
        public int UserId { get; set; }

        public User User { get; set; }
        public List<Trail_point> Trail_points { get; set; } = new();
        public int Order { get; set; }

    }
}
