using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVConlineticariotomasyon.Models.Siniflar;

namespace MVConlineticariotomasyon.Controllers
{
    public class SatisController : Controller
    {
        // GET: Satis

        Context context = new Context();
        public ActionResult Index()
        {
            var degerler= context.SatisHarekets.ToList();
            return View(degerler);
        }
        [HttpGet]
        public ActionResult YeniSatis()
        {
    




            List<SelectListItem> deger1= (from x in context.Urunlers.ToList()
                                          select new SelectListItem
                                          {
                                              Text=x.Urunad,
                                              Value=x.Urunid.ToString(),
                                              
                                          }
                                          ).ToList();

            List<SelectListItem> deger2 = (from x in context.Musteris.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.MusteriAd + " " + x.MusteriSoyad,
                                               Value = x.Musteriid.ToString(),

                                           }
                                         ).ToList();

            List<SelectListItem> deger3 = (from x in context.Personels.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.PersonelAd + " " + x.PersonelSoyad,
                                               Value = x.Personelid.ToString(),

                                           }
                                        ).ToList();
            ViewBag.dgr1 = deger1;
            ViewBag.dgr2 = deger2;
            ViewBag.dgr3 = deger3;

            return View();
        }
        [HttpPost]
        public ActionResult YeniSatis(SatisHareket S)
        {
           S.Tarih = DateTime.Parse(DateTime.Now.ToShortDateString());
            context.SatisHarekets.Add(S);
            context.SaveChanges();
            return RedirectToAction("Index");
  
        }

        public ActionResult SatisGetir( int id)
        {

            List<SelectListItem> deger1 = (from x in context.Urunlers.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.Urunad,
                                               Value = x.Urunid.ToString(),

                                           }
                                        ).ToList();

            List<SelectListItem> deger2 = (from x in context.Musteris.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.MusteriAd + " " + x.MusteriSoyad,
                                               Value = x.Musteriid.ToString(),

                                           }
                                         ).ToList();

            List<SelectListItem> deger3 = (from x in context.Personels.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.PersonelAd + " " + x.PersonelSoyad,
                                               Value = x.Personelid.ToString(),

                                           }
                                        ).ToList();
            ViewBag.dgr1 = deger1;
            ViewBag.dgr2 = deger2;
            ViewBag.dgr3 = deger3;


            var degerler = context.SatisHarekets.Find(id);
            return View("SatisGetir",degerler);
            

        }

        public ActionResult SatisGuncelle(SatisHareket S)
        {
            var satisdeger = context.SatisHarekets.Find(S.Satisid);
            satisdeger.Urunid= S.Urunid;
            satisdeger.Musteriid= S.Musteriid;
            satisdeger.Personelid= S.Personelid;
            satisdeger.Adet= S.Adet;
            satisdeger.BirimFiyat= S.BirimFiyat;
            satisdeger.ToplamTutar = S.ToplamTutar;
            satisdeger.Tarih = S.Tarih;
            context.SaveChanges();
            return RedirectToAction("Index");

        }

        public ActionResult SatisDetay(int id)
        {
            var deger = context.SatisHarekets.Where(x => x.Satisid == id).ToList();
            return View(deger);
        }

        
    }
}