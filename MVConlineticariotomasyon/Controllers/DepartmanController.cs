using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVConlineticariotomasyon.Models.Siniflar;

namespace MVConlineticariotomasyon.Controllers
{
    public class DepartmanController : Controller
    {
        // GET: Departman

        Context context = new Context();
        public ActionResult Index()
        {
            var degerler = context.Departmans.Where(x => x.Durum == true).ToList();
            return View(degerler);
        }

        [HttpGet]
        public ActionResult DepartmanEkle()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DepartmanEkle(Departman D)
        {
            D.Durum = true;
            context.Departmans.Add(D);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult DepartmanSil(int id)
        {
            var depsil = context.Departmans.Find(id);
            depsil.Durum = false;
            context.SaveChanges();
            return RedirectToAction("Index");

        }

        public ActionResult DepartmanGetir(int id)
        {
            var dprtmn = context.Departmans.Find(id);
                return View("DepartmanGetir", dprtmn);
        }

        public ActionResult Departmanguncelle(Departman D)
        {
            var dep = context.Departmans.Find(D.Departmanid);
            dep.Departmanid = D.Departmanid;
            dep.DepartmanAd = D.DepartmanAd;
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult DepartmanDetay(int id)
        {
            var depdegerler = context.Personels.Where(x=> x.Departmanid == id).ToList();
            var deger = context.Departmans.Where(x => x.Departmanid == id).Select(y => y.DepartmanAd).FirstOrDefault();
            ViewBag.d = deger;
            return View(depdegerler);
        }

        public ActionResult DepartmanDetaySatis(int id) 
        {
            var degerler = context.SatisHarekets.Where(x=> x.Personelid == id).ToList();
            var pers = context.Personels.Where(x=> x.Personelid== id).Select(y=> y.PersonelAd + " " + y.PersonelSoyad).FirstOrDefault();
            ViewBag.dpersonel= pers;
            return View(degerler);
        }
    }
}