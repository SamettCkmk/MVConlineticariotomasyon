using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVConlineticariotomasyon.Models.Siniflar
{
    public class SatisHareket
    {
        [Key]


        public int Satisid { get; set; }
        public DateTime Tarih { get; set; }
        public int Adet { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal ToplamTutar { get; set; }

        public int Urunid { get; set; }
        public int Musteriid {  get; set; }
        public int Personelid { get; set; }
       

        public  virtual Urunler Urunler { get; set; }
        public virtual Musteri Musteri { get; set; }
        public virtual Personel Personel { get; set; }

    }
}