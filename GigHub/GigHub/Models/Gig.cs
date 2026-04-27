using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GigHub.Models
{
    public class Gig
    {
        public int Id { get; set; }

        public ApplicationUser Artist { get; set; }

        [Required]
        public string ArtistId { get; set; }

        [Required]
        public DateTime DateTime { get; set; }

        [Required]
        [StringLength(255)]
        public string Venue { get; set; }

        public Genre Genre { get; set; }

        [Required]
        public byte GenreId { get; set; }

        public bool HasPresale { get; set; }

        [Column(TypeName = "decimal")]
        public decimal? PresalePrice { get; set; }

        public DateTime? PresaleStart { get; set; }

        public DateTime? PresaleEnd { get; set; }

        [NotMapped]
        public bool IsPresaleActive =>
            HasPresale &&
            PresaleStart.HasValue &&
            PresaleEnd.HasValue &&
            PresaleStart.Value <= DateTime.Now &&
            PresaleEnd.Value >= DateTime.Now;

        [NotMapped]
        public bool IsPresaleUpcoming =>
            HasPresale &&
            PresaleStart.HasValue &&
            PresaleStart.Value > DateTime.Now;
    }
}