using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MVConlineticariotomasyon.Models.Siniflar
{
    public class Kategori
    {
        [Key]
        public int Kategoriid { get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(50)]
        public string Kategoriad { get; set; }
        public ICollection< Urunler> Urunlers { get; set; }


    }
}