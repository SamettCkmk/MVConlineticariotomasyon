using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MVConlineticariotomasyon.Models.Siniflar
{
    public class Giderler
    {
        [Key]
        public int Giderid {  get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(50)]
        public string GiderAciklama {  get; set; }
        public DateTime GiderTarih {  get; set; }
        public decimal GiderTutar {  get; set; }
    }
}