using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MVConlineticariotomasyon.Models.Siniflar
{
    public class Admin
    {

        [Key]
        public int Adminid { get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(20)]
        public string AdminAd { get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(8)]
        public string AdminSifre {  get; set; }
        [Column(TypeName = "Varchar")]
        [StringLength(10)]
        public string AdminYetki {  get; set; }


    }
}