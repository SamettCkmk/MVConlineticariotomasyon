using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVConlineticariotomasyon.Models.Siniflar;

namespace MVConlineticariotomasyon.Controllers
{
    public class UrunDetayController : Controller
    {
        // GET: UrunDetay
        Context context =new Context();
        public ActionResult Index()
        {
            Class2 cs = new Class2();

            cs.Deger1=context.Urunlers.Where(x=>x.Urunid== 1).ToList();
            cs.Deger2=context.Detays.Where(y=>y.DetayID== 1).ToList();
            return View(cs);
        }
    }
}