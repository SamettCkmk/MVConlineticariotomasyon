using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVConlineticariotomasyon.Models.Siniflar;

namespace MVConlineticariotomasyon.Controllers
{
    public class PersonelController : Controller
    {
        // GET: Personel

        Context context = new Context();
        public ActionResult Index()
        {

            var degerler=context.Personels.ToList();
            return View(degerler);
        }

        [HttpGet]
        public ActionResult PersonelEkle()
        {
            List<SelectListItem> deger1 = (from x in context.Departmans.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.DepartmanAd,
                                               Value = x.Departmanid.ToString()

                                           }).ToList();
            ViewBag.dgr1 = deger1;

            return View();
        }
        [HttpPost]
        public ActionResult PersonelEkle(Personel p)
        {
            context.Personels.Add(p);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult PersonelGetir(int id)
        {
            List<SelectListItem> deger1 = (from x in context.Departmans.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.DepartmanAd,
                                               Value = x.Departmanid.ToString()

                                           }).ToList();
            ViewBag.dgr1 = deger1;
            var persnl = context.Personels.Find(id);
            return View("PersonelGetir",persnl);
        }

        public ActionResult PersonelGuncelle(Personel P)
        {
            var pers=context.Personels.Find(P.Personelid);
            pers.Personelid= P.Personelid;
            pers.PersonelAd = P.PersonelAd;
            pers.PersonelSoyad = P.PersonelSoyad;
            pers.PersonelGorsel = P.PersonelGorsel;
            pers.Departmanid = P.Departmanid;
            context.SaveChanges();

            return RedirectToAction("Index");
        }

        public ActionResult PersonelListe()
        {
            var sorgu=context.Personels.ToList();
            return View(sorgu);
        }
    }
}