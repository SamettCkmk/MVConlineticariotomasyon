using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using MVConlineticariotomasyon.Models.Siniflar;

namespace MVConlineticariotomasyon.Controllers
{
    public class IstatistikController : Controller
    {
        Context context = new Context();
        // GET: Istatistik
        public ActionResult Index()
        {
            var deger1 = context.Musteris.Count().ToString();
            ViewBag.d1 = deger1;

            var deger2 = context.Urunlers.Count().ToString();
            ViewBag.d2 = deger2;

            var deger3 = context.Personels.Count().ToString();
            ViewBag.d3 = deger3;

            var deger4 = context.Kategoris.Count().ToString();
            ViewBag.d4 = deger4;

            var deger5 = context.Urunlers.Sum(x => x.Stok).ToString();
            ViewBag.d5 = deger5;

            var deger6 = (from x in context.Urunlers select x.Marka).Distinct().Count().ToString();
            ViewBag.d6 = deger6;

            var deger7 = context.Urunlers.Count(x => x.Stok <= 10).ToString();
            ViewBag.d7 = deger7;

            var deger8 = (from x in context.Urunlers orderby x.Satisfiyati descending select x.Urunad).FirstOrDefault();
            ViewBag.d8 = deger8;

            var deger9 = (from x in context.Urunlers orderby x.Satisfiyati ascending select x.Urunad).FirstOrDefault();
            ViewBag.d9 = deger9;

            var deger10 = context.Urunlers.GroupBy(x => x.Marka).OrderByDescending(y => y.Count()).Select(z => z.Key).FirstOrDefault();
            ViewBag.d10 = deger10;

            var deger11 = context.Musteris.Where(c => c.Musteriid == (context.SatisHarekets.GroupBy(x => x.Musteriid).OrderByDescending(y => y.Count()).Select(z => z.Key).FirstOrDefault())).Select(k => k.MusteriAd).FirstOrDefault();
            ViewBag.d11 = deger11;

            var deger12 = context.Urunlers.Count(x => x.Urunad == "Laptop").ToString();
            ViewBag.d12 = deger12;

            var deger13 = context.Urunlers.Where(q => q.Urunid == (context.SatisHarekets.GroupBy(x => x.Urunid).OrderByDescending(y => y.Count()).Select(z => z.Key).FirstOrDefault())).Select(a => a.Urunad).FirstOrDefault();
            ViewBag.d13 = deger13;

            var deger14 = context.SatisHarekets.Sum(x => x.ToplamTutar).ToString();
            ViewBag.d14 = deger14;

            DateTime bugun = DateTime.Today;

            var deger15 = context.SatisHarekets.Count(x => x.Tarih == bugun).ToString();
            ViewBag.d15 = deger15;

            var deger16 = context.SatisHarekets.Where(x => x.Tarih == bugun).Sum(y =>(decimal?) y.ToplamTutar).ToString();
            ViewBag.d16 = deger16;

            return View();
        }

        public ActionResult BasitTablolar()
        {
            var sorgu = from x in context.Musteris
                        group x by x.MusteriSehir into G
                        select new SinifGrup
                        {
                            Sehir = G.Key,
                            Sayi = G.Count()
                        };

            return View(sorgu.ToList());
        }

        public PartialViewResult Partial1()
        {
            var sorgu2 = from x in context.Personels
                         group x by x.Departman.DepartmanAd into G
                         select new SinifGrup2
                         {
                             Departman = G.Key,
                             Sayi = G.Count()
                         };
            return PartialView(sorgu2.ToList());
        }

        public PartialViewResult Partial2()
        {
            var sorgu=context.Musteris.ToList();
            return PartialView(sorgu.ToList());
        }

        public PartialViewResult Partial3()
        {
            var sorgu=context.Urunlers.ToList();
            return PartialView(sorgu.ToList());
        }

        public PartialViewResult Partial4()
        {
            var sorgu4 = from x in context.Urunlers
                        group x by x.Marka into g
                        select new SinifGrup4
                        {
                            Marka = g.Key,
                            Sayi = g.Count()
                        };

            return PartialView(sorgu4.ToList());
                
        }
    }

}