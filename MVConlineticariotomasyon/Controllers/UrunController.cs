using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVConlineticariotomasyon.Models.Siniflar;

namespace MVConlineticariotomasyon.Controllers
{
    public class UrunController : Controller
    {
        // GET: Urun
        Context context = new Context();
        public ActionResult Index(string p)
        {
            var urunler = from x in context.Urunlers select x;
            if(!string.IsNullOrEmpty(p))
            {
                urunler = urunler.Where(z => z.Urunad.Contains(p));
            }
            return View(urunler.ToList());
        }

        [HttpGet]
        public ActionResult YeniUrun()
        {
            List<SelectListItem> deger1 = (from x in context.Kategoris.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.Kategoriad,
                                               Value = x.Kategoriid.ToString()

                                           }).ToList();
            ViewBag.dgr1 = deger1;

            return View();
        }

        [HttpPost]
        public ActionResult YeniUrun(Urunler U)
        {
            context.Urunlers.Add(U);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult UrunSil(int id)
        {
            var sildegerler = context.Urunlers.Find(id);
            sildegerler.Durum = false;
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult UrunGetir(int id)
        {

            List<SelectListItem> deger1 = (from x in context.Kategoris.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.Kategoriad,
                                               Value = x.Kategoriid.ToString()

                                           }).ToList();
            ViewBag.dgr1 = deger1;

            var urundeger = context.Urunlers.Find(id);
            return View("UrunGetir", urundeger);
        }

        public ActionResult UrunGuncelle(Urunler p)
        {
            var urun = context.Urunlers.Find(p.Urunid);
            urun.Urunad = p.Urunad;
            urun.Marka = p.Marka;
            urun.Stok = p.Stok;
            urun.Alisfiyati = p.Alisfiyati;
            urun.Satisfiyati = p.Satisfiyati;
            urun.UrunGorsel = p.UrunGorsel;
            urun.Kategoriid = p.Kategoriid;
            urun.Durum = p.Durum;
            context.SaveChanges();
            return RedirectToAction("Index");

        }

        public ActionResult UrunListesi()
        {
            var deger1 = context.Urunlers.ToList();
            return View(deger1);
        }


    }
}