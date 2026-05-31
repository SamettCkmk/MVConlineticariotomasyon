using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVConlineticariotomasyon.Models.Siniflar;
using System.Web.Security;

namespace MVConlineticariotomasyon.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login

        Context context=new Context();
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public PartialViewResult Partial1()
        {
            return PartialView();
        }

        [HttpPost]
        public PartialViewResult Partial1(Musteri S)
        {
            context.Musteris.Add(S);
            context.SaveChanges();
            return PartialView();
        }

        [HttpGet]
        public ActionResult MusteriLogin1()
        {
            return View();
        }

        [HttpPost]
        public ActionResult MusteriLogin1(Musteri M)
        {
            var bilgi=context.Musteris.FirstOrDefault(x=>x.MusteriMail==M.MusteriMail && x.MusteriSifre==M.MusteriSifre);
            if (bilgi!=null)
            {
                FormsAuthentication.SetAuthCookie(bilgi.MusteriMail, false);
                Session["MusteriMail"] = bilgi.MusteriMail.ToString();
                return RedirectToAction("Index", "CariPanel");

            }
            else
            {
                return RedirectToAction("Index","Login");

            }
           
        }

        [HttpGet]
        public ActionResult AdminLogin()

        {
            return View();
        }

        public ActionResult AdminLogin(Admin A)
        {
            var bilgiler = context.Admins.FirstOrDefault(x => x.AdminAd == A.AdminAd && x.AdminSifre == A.AdminSifre);
            if (bilgiler!=null) 
            {
                FormsAuthentication.SetAuthCookie(bilgiler.AdminAd, false);
                Session["AdminAd"]=bilgiler.AdminAd.ToString();
                return RedirectToAction("Index", "Kategori");
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }
        }
    }
}