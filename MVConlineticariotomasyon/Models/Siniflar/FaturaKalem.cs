using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MVConlineticariotomasyon.Models.Siniflar
{
    public class FaturaKalem
    {

        [Key]
        public int Faturakalemid {  get; set; }
        [Column(TypeName ="Varchar")]
        [StringLength(100)]
        public string FaturakalemAciklama {  get; set; }
        public int FaturakalemMiktar {  get; set; }
        public decimal BirimFiyat {  get; set; }
        public decimal Tutar {  get; set; }
        public int Faturaid { get; set; }
        public  virtual Faturalar Faturalar { get; set; }

    }
}