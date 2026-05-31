using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVConlineticariotomasyon.Models.Siniflar;

namespace MVConlineticariotomasyon.Controllers
{
    public class FaturalarController : Controller
    {
        // GET: Faturalar

        Context context =new Context();
        public ActionResult Index()
        {
            var liste = context.Faturalars.ToList();
            return View(liste);

        }

        [HttpGet]
        public ActionResult FaturaEkle( )
        {
            return View(); 
        }

        [HttpPost]
        public ActionResult FaturaEkle(Faturalar f)
        {
            context.Faturalars.Add(f);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult FaturaGetir(int id)
        {
            var fatura = context.Faturalars.Find(id);
            return View("FaturaGetir",fatura);
        }

        public ActionResult FaturaGuncelle(Faturalar F)
        {
            var faturadeger = context.Faturalars.Find(F.Faturaid);
            faturadeger.Faturaid= F.Faturaid;
            faturadeger.FaturaSeriNo = F.FaturaSeriNo;
            faturadeger.FaturaSiraNo = F.FaturaSiraNo;
            faturadeger.VergiDairesi = F.VergiDairesi;
            faturadeger.TeslimEden = F.TeslimEden;
            faturadeger.TeslimAlan = F.TeslimAlan;
            faturadeger.Tarih = F.Tarih;
            faturadeger.Saat = F.Saat;
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult FaturaDetay(int id)
        {
            var fatdegerler = context.FaturaKalems.Where(x => x.Faturaid == id).ToList();
           
            return View(fatdegerler);
        }

        [HttpGet]
        public ActionResult YeniKalem()
        {
            return View();
        }

        [HttpPost]
        public ActionResult YeniKalem(FaturaKalem P)
        {
            context.FaturaKalems.Add(P);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}