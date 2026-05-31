using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVConlineticariotomasyon.Models.Siniflar;

namespace MVConlineticariotomasyon.Controllers
{
    public class YapilacaklarController : Controller
    {
        // GET: Yapilacaklar
        Context context=new Context();
        public ActionResult Index()
        {
            var deger1=context.Urunlers.Count().ToString();
            ViewBag.d1 = deger1;
          
            var deger2=(from x in context.Musteris select x.MusteriSehir).Distinct().Count().ToString();
            ViewBag.d2 = deger2;

            var deger3=context.Musteris.Count().ToString();
            ViewBag.d3 = deger3;

            var deger4=context.SatisHarekets.Count().ToString();
            ViewBag.d4 = deger4;

            var yapilacaklar = context.Yapilacaklars.ToList();

            return View(yapilacaklar);
        }
    }
}