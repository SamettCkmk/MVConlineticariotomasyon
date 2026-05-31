using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MVConlineticariotomasyon.Models.Siniflar
{
    public class Faturalar
    {
        [Key]
        public int Faturaid {  get; set; }

        [Column(TypeName = "Varchar")]
        [StringLength(5)]
        public string FaturaSeriNo {  get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(10)]
        public string FaturaSiraNo {  get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(30)]
        public string VergiDairesi {  get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(30)]
        public string TeslimEden {  get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(30)]
        public string TeslimAlan {  get; set; }
        public DateTime Tarih {  get; set; }

        [Column(TypeName = "char")]
        [StringLength(5)]
        public string Saat {  get; set; }

        public decimal ToplamTutar {  get; set; }


        public ICollection< FaturaKalem> FaturaKalems { get; set; }

    }
}