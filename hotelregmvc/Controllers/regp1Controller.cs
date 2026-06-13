using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using hotelregmvc.Models;

namespace hotelregmvc.Controllers
{
    public class regp1Controller : Controller
    {
        // GET: regp1
        reg rh = new reg();
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult Create()
        {
            List<SelectListItem> clist = new List<SelectListItem>();
            clist.Add(new SelectListItem() { Text = "select country", Value = "0" });
            foreach (var item in rh.getcountry().ToList())
            {
                clist.Add(new SelectListItem() { Text = item.country });
            }
            TempData["countryvalues"] =clist;
            TempData.Keep();
            TempData["langvalues"] = rh.getlang();
            TempData.Keep();
            return View();
        }
        //[HttpPost]
        //public ActionResult Create(FormCollection collection, reg c)
        //{
        //    try
        //    {
        //        //if (ModelState.IsValid)
        //        //{
        //        if (!ModelState.IsValid)
        //        {
        //            ViewBag.Error = "Validation Failed. Please check your inputs.";
        //            return View();
        //        }
        //        string langs = string.Empty;
        //        foreach (var item in c.getlang())
        //        {
        //            if (collection[item.lang].ToString().Contains("true"))
        //            {
        //                langs = langs + "," + item.lang;
        //            }

        //        }
        //        c.lang = langs;
        //        rh.insert(c);
        //        ViewBag.Message = "data inserted";
        //        //return View();

        //        //}

        //        return RedirectToAction("page2");
        //    }
        //    catch
        //    {
        //        return View();
        //    }

        //}

         [HttpPost]
        public ActionResult Create(FormCollection collection, reg c)
        {
            try
            {
                // Secure password storage
                //c.password = rh.HashPassword(c.password);
                //c.cpassword = c.password; // Store hashed confirmation password
                if (!ModelState.IsValid)
                {
                    string langs = string.Empty;
                    foreach (var item in rh.getlang())  // Fix: Use rh.getlang()
                    {
                        if (collection[item.lang] != null && collection[item.lang] == "true")
                        {
                            langs += "," + item.lang;
                        }
                    }
                    c.lang = langs.TrimStart(','); // Remove leading comma
                    rh.insert(c); 
                    ViewBag.Message = "Registration Successful!";
                }
              
                
                if (ViewBag.Message = true)
                {


                    return View("page2");
                }// Redirect after success
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error: " + ex.Message;
                return View();
            }
        }


        public ActionResult page2()
        {
            return View();
        }
        //public ActionResult login()
        //{

        //    string uname, pwd;
        //    uname = rh.uname;
        //    pwd = rh.password;
        //    if (rh.Login(uname, pwd,rh))
        //    {
        //        return RedirectToAction("Registerdetails");
        //    }
        //    return View();
        //}
        //public string Registerdetails()
        //{
        //    return "register";
        //}
    }
}