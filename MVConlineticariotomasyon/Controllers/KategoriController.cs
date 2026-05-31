using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVConlineticariotomasyon.Models.Siniflar;
using PagedList;
using PagedList.Mvc;

namespace MVConlineticariotomasyon.Controllers
{
    public class KategoriController : Controller
    {
        // GET: Kategori
        Context contex = new Context();
        public ActionResult Index(int sayfa=1)

            
        {
            var degerler = contex.Kategoris.ToList().ToPagedList(sayfa, 4);
            return View( degerler);
        }

        [HttpGet]
        public ActionResult KategoriEkle()
        {
            return View();
        }

        [HttpPost]
        public ActionResult KategoriEkle( Kategori k)
        {
            contex.Kategoris.Add(k);
            contex.SaveChanges();
           return RedirectToAction("Index");
        }

        public ActionResult KategoriSil( int id)
        {
            var ktgr = contex.Kategoris.Find(id);
            contex.Kategoris.Remove(ktgr);
            contex.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult KategoriGetir(int id)
        {
            var kategori = contex.Kategoris.Find(id);
            return View("KategoriGetir",kategori);
        }

        public ActionResult KategoriGuncelle(Kategori k)
        {
            var kategori = contex.Kategoris.Find(k.Kategoriid);
            kategori.Kategoriad = k.Kategoriad;
            contex.SaveChanges();
            return RedirectToAction("Index");
        }

        
    }
    
}