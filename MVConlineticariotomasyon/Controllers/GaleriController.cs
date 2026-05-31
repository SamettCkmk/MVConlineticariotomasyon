using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVConlineticariotomasyon.Models.Siniflar;

namespace MVConlineticariotomasyon.Controllers
{
    public class GaleriController : Controller
    {
        // GET: Galeri

        Context context=new Context();
        public ActionResult Index()
        {
            var deger=context.Urunlers.ToList();
            return View(deger);
        }
    }
}