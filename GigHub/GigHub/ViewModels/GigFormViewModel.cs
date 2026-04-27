using GigHub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace GigHub.ViewModels
{
    public class GigFormViewModel
    {
        public int Id { get; set; }

        public string Heading { get; set; }

        [Required]
        [StringLength(255)]
        public string Venue { get; set; }

        [Required]
        [FutureDate]
        public string Date { get; set; }

        [Required]
        [ValidTime]
        public string Time { get; set; }

        [Required]
        public byte Genre { get; set; }

        public IEnumerable<Genre> Genres { get; set; }

        public bool HasPresale { get; set; }

        [Display(Name = "Presale Price (£)")]
        [Range(0.01, 9999.99, ErrorMessage = "Price must be between £0.01 and £9,999.99")]
        public decimal? PresalePrice { get; set; }

        [Display(Name = "Presale Opens")]
        [ValidDate(ErrorMessage = "Enter a valid date (eg 26 Jun 2017)")]
        public string PresaleStart { get; set; }

        [Display(Name = "Presale Closes")]
        [ValidDate(ErrorMessage = "Enter a valid date (eg 26 Jun 2017)")]
        public string PresaleEnd { get; set; }

        public DateTime GetDateTime()
        {
            return DateTime.ParseExact(
                string.Format("{0} {1}", Date, Time),
                "d MMM yyyy HH:mm",
                CultureInfo.InvariantCulture);
        }
    }
}