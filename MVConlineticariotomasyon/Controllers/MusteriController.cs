using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVConlineticariotomasyon.Models.Siniflar;

namespace MVConlineticariotomasyon.Controllers
{
    public class MusteriController : Controller
    {
        // GET: Musteri

        Context context = new Context();
        public ActionResult Index()
        {
            var degerler = context.Musteris.Where(x=>x.Durum==true).ToList();
            return View(degerler);
        }

        [HttpGet] public ActionResult YeniMusteri()
        {
            return View();
        }

        [HttpPost] public ActionResult YeniMusteri(Musteri m)
        {
            m.Durum = true;
            context.Musteris.Add(m);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult MusteriSil(int id)
        {
            var mustr = context.Musteris.Find(id);
            mustr.Durum = false;
            context.SaveChanges();
            return RedirectToAction("Index");


        }

        public ActionResult MusteriGetir(int id)
        {
            var mstr= context.Musteris.Find(id);
            return View("MusteriGetir",mstr);
        }
        
        public ActionResult MusteriGuncelle(Musteri M)
        {
            if(!ModelState.IsValid)
            {
                return View("MusteriGetir");
            }
            var musteri = context.Musteris.Find(M.Musteriid);
            musteri.MusteriAd = M.MusteriAd;
            musteri.MusteriSoyad=M.MusteriSoyad;
            musteri.MusteriSehir = M.MusteriSehir;
            musteri.MusteriMail = M.MusteriMail;
            context.SaveChanges();
            return RedirectToAction("Index");

        }

        public ActionResult MusteriSatisGecmisi(int id)
        {
            var degerler = context.SatisHarekets.Where(x => x.Musteriid == id).ToList();
            var musteri = context.Musteris.Where(x => x.Musteriid == id).Select(y => y.MusteriAd + " " +  y.MusteriSoyad).FirstOrDefault();
            ViewBag.musteridetay=musteri;
            return View(degerler);
        }

        public ActionResult MusteriListe()
        {
            var sorgu = context.Musteris.ToList();
            return View(sorgu);
        }
    }
}