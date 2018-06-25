using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using practice.Models;

namespace practice.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult show()
        {
            var obj = db_manager.show_record();
            return View(obj);
        }

        public ActionResult show_hospital()
        {
            var obj = db_manager_hospital.show_record();
            return View(obj);
        }
        public  ActionResult show_form()
        {
            return View();
        }

        public ActionResult show_patient_form()
        {
            return View();
        }
        [HttpPost]
        public ActionResult patient_form_process(hospital n)
        {
            db_manager_hospital.insert_patient_record(n);

            return Redirect("~/home/show_hospital");
        }
        [HttpPost]
        public ActionResult simple_form(name name)
        {

            db_manager.insert_record(name);

            return Redirect("~/home/show");
        }
        public ActionResult delete(int id)
        {
            db_manager.delete_patient(id);
            return Redirect("~/home/show");
        }
        public ActionResult edit(int id)
        {
            name n = db_manager.edit_product(id);

            return View(n);
            
        }
        public ActionResult save(name n)
        {

            db_manager.save(n);
            return Redirect("~/home/show");
        }
        public ActionResult delete_patient(int id)
        {
            db_manager_hospital.delete_p(id);
            return Redirect("~/home/just_delete");
        }
        public ActionResult edit_patient(int id)
        {
                hospital n = db_manager_hospital.edit_p(id);
                return View(n);
        }
        public ActionResult save_patient(hospital n)
        {
            db_manager_hospital.save(n);
            return Redirect("~/home/just_edit");
        }

        public ActionResult show_doctor_form()
        {
            return View();
        }
        [HttpPost]
        public ActionResult doctor_form_process(doctors n)
        {
            db_manager_hospital.insert_doctor_record(n);

            return Redirect("~/home/show_doctor");
        }
        public ActionResult show_doctor()
        {
            var obj = db_manager_hospital.show_doctor_record();
            return View(obj);
        }
        public ActionResult delete_doctor(int id)
        {
            db_manager_hospital.delete_d(id);
            return Redirect("~/home/delete_doctors");
        }

        public ActionResult edit_doctor(int id)
        {
            doctors n = db_manager_hospital.edit_d(id);
            return View(n);
        }

        public ActionResult save_doctor(doctors n)
        {
            db_manager_hospital.save_doctor(n);
            return Redirect("~/home/show_doctor_edit");
        }

        
        public ActionResult show_diag_form()
        {
            return View();
        }
        [HttpPost]
        public ActionResult diag_form_process(diagnosis n)
        {
            db_manager_hospital.insert_diagnosis_record(n);

            return Redirect("~/home/show_diagnosis");
        }
        public ActionResult show_diagnosis()
        {
            var obj = db_manager_hospital.show_diagnosis_record();
            return View(obj);
        }

       
        public ActionResult delete_dia(int id)
        {
            db_manager_hospital.delete_diagnosis(id);
            return Redirect("~/home/show_diagnosis_delete");
        }

        public ActionResult edit_dia(int id)
        {
            diagnosis n = db_manager_hospital.edit_diagnosis(id);
            return View(n);
        }

        public ActionResult save_diagnosis(diagnosis n)
         {
           db_manager_hospital.save_diagn(n);
         return Redirect("~/home/show_diagnosis_edit");
        }
        public ActionResult show_bill()
        {
            var obj = db_manager_hospital.show_patient_bill();
            return View(obj);
        }


        public ActionResult delete_bill_record(int id)
        {
            db_manager_hospital.delete_bill(id);
            return Redirect("~/home/show_bill_delete");
        }

        public ActionResult edit_bill_record(int id)
        {
            bill n = db_manager_hospital.edit_bill(id);
           return View(n);
        }

        public ActionResult save_bill(bill n)
        {
            db_manager_hospital.save_patient_bill(n);
            return Redirect("~/home/show_bill_edit");
        }



        public ActionResult show_bill_form()
        {
            return View();
        }
        [HttpPost]
        public ActionResult bill_form_process(bill n)
        {
           db_manager_hospital.insert_bill_record(n);

         return Redirect("~/home/show_bill");
        }
          

        public ActionResult just_edit()
        {
            var obj = db_manager_hospital.show_record();
            return View(obj);
        }

        public ActionResult just_delete()
        {
            var obj = db_manager_hospital.show_record();
            return View(obj);
        }

        public ActionResult show_doctor_edit()
        {
            var obj = db_manager_hospital.show_doctor_record();
            return View(obj);
        }

        public ActionResult delete_doctors()
        {
            var obj = db_manager_hospital.show_doctor_record();
            return View(obj);
        }

        public ActionResult show_diagnosis_edit()
        {
            var obj = db_manager_hospital.show_diagnosis_record();
            return View(obj);
        }

        public ActionResult show_diagnosis_delete()
        {
            var obj = db_manager_hospital.show_diagnosis_record();
            return View(obj);
        }

        public ActionResult show_bill_edit()
        {
            var obj = db_manager_hospital.show_patient_bill();
            return View(obj);
        }

        public ActionResult show_bill_delete()
        {
            var obj = db_manager_hospital.show_patient_bill();
            return View(obj);
        }


    }
}