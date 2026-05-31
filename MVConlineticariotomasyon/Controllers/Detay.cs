using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVConlineticariotomasyon.Controllers
{
    public class Detay
    {
        [Key] public int Id { get; set; }
        public int DetayID { get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(30)]
        public string  UrunAd { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(2300)]
        public string UrunBilgi { get; set; }
    }
}