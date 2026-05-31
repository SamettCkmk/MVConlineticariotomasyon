using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVConlineticariotomasyon.Models.Siniflar;

namespace MVConlineticariotomasyon.Controllers
{
    public class CariPanelController : Controller
    {
        // GET: CariPanel

        Context context =new Context();
        [Authorize]
        public ActionResult Index()
        {
            var mail = (string)Session["MusteriMail"];
            var deger=context.Musteris.FirstOrDefault(x=>x.MusteriMail==mail);
            ViewBag.m = mail;
            return View(deger);
        }

        public ActionResult Siparislerim()
        {
            var mail = (string)Session["MusteriMail"];
            var id=context.Musteris.Where(x=>x.MusteriMail==mail.ToString()).Select(y=>y.Musteriid).FirstOrDefault();
            var degerler = context.SatisHarekets.Where(x => x.Musteriid == id).ToList();
            return View(degerler);
        }
    }
}