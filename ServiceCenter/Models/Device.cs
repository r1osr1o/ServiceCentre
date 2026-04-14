using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceCenter.Models
{
    public class Device
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ClientId { get; set; }

        [Required]
        [StringLength(50)]
        public string Type { get; set; }

        [Required]
        [StringLength(100)]
        public string Brand { get; set; }

        [Required]
        [StringLength(100)]
        public string Model { get; set; }

       
        [StringLength(100)]
        public string? SerialNumber { get; set; }

        [StringLength(50)]
        public string? Imei { get; set; }

        [StringLength(500)]
        public string? Appearance { get; set; }

        [StringLength(500)]
        public string? Equipment { get; set; }

        [StringLength(100)]
        public string? Password { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("ClientId")]
        public virtual Client Client { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
    }
}