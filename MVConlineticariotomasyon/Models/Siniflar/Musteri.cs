using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MVConlineticariotomasyon.Models.Siniflar
{
    public class Musteri
    {

        [Key]
        public int Musteriid { get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(30)]
        public string MusteriAd {  get; set; }
        [Column(TypeName ="Varchar")]
        [StringLength(20,ErrorMessage ="20 Karakterden Fazla Giremezsiniz")]
        public string MusteriSoyad {  get; set; }
        [Column(TypeName ="Varchar")]
        [StringLength(10)]
        [Required(ErrorMessage ="Bu Alanı Boş Geçemezsiniz")]
        public string MusteriSehir {  get; set; }
        [Column (TypeName ="Varchar")]
        [StringLength(50)]
        public string MusteriMail {  get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(20)]
        public string MusteriSifre{ get; set; }
        public bool Durum { get; set; }


       

        public ICollection<SatisHareket> SatisHarekets { get; set; }





    }
}