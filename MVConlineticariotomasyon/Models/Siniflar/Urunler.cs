using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MVConlineticariotomasyon.Models.Siniflar
{
    public class Urunler
    {
        [Key]
        public int Urunid { get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(30)]

        [Display(Name ="Ürün Adı")]
        public string Urunad { get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(30)]
        public string Marka { get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(250)]

        [Display(Name = "Ürün Görseli")]
        public string UrunGorsel { get; set; }
        public short Stok { get; set; }
        [Display(Name = "Ürün Alış Fiyatı")]
        public decimal Alisfiyati { get; set; }
        [Display(Name = "Ürün Satış Fiyatı")]
        public decimal Satisfiyati { get; set; }
        public bool Durum { get; set; }
        [Display(Name = "Kategori")]
        public int Kategoriid { get; set; }
        public virtual Kategori Kategori { get; set; }


        public ICollection<SatisHareket> SatisHarekets { get; set; }






    }
}