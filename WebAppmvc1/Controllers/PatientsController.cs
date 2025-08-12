
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WebAppmvc1.Models;

namespace WebAppmvc1.Controllers
{
    public class PatientsController : Controller
    {
        //GET:Patients  
        //public ActionResult DisplayPatients()
        public ViewResult DisplayPatients()
        {
            PatientModelManager patientmodelmanager=new PatientModelManager();
            List<Patient>patients =patientmodelmanager.GetPatients();
            //Getpatient() Method is going to retrun list of Patient
            ViewResult viewResult = View(patients);
            // Action Method (return View(patients));
            return viewResult;

        }
        //Post:Patients
        [HttpPost]
        public  ActionResult CreatePatient(Patient patient)
        {
            if (ModelState.IsValid)
            {
                PatientModelManager patientmodelmanager = new PatientModelManager();
                bool isCreated = patientmodelmanager.CreatePatient(patient);

                if (isCreated == true)
                {
                    return RedirectToAction("DisplayPatients");
                }
                else
                {
                    return View();
                }
            }
            else
            {
                return View(patient);
            }

        }
        [HttpGet]
        //Get:Patient
        public ActionResult CreatePatient()
        {
            Patient patient = new Patient();
            return View(patient);
        }

        //Get:EditPatient
        [HttpGet]
        public ActionResult EditPatient(int id)
        {
            PatientModelManager patientModelmanager = new PatientModelManager();
           List<Patient>patients=patientModelmanager.GetPatients();
            //Getpatient() Method is going to retrun list of Patient
            Patient patientModel=new Patient();
            foreach(var patient in patients)

            {
                if(patient.Pid == id)
                {
                    patientModel.Pid =patient.Pid;
                    patientModel.Fname = patient.Fname;
                    patientModel.Lname = patient.Lname;
                    patientModel.Age = patient.Age;
                    patientModel.Bg = patient.Bg;
                }
                
            }
            return View(patientModel);
        }
        //post:EditPatient
        [HttpPost]
        public ActionResult EditPatient(Patient patient)
        {
            PatientModelManager patientModelManager = new PatientModelManager();
            bool isCreated=patientModelManager.EditPatient(patient);
            if (isCreated==true)
            {
                return RedirectToAction("DisplayPatients");
            }
            else
            {
                return View(patient);
            }
        }
        //Delete the Patient Controllere
        public ActionResult DeletePatient(int id)
        {
            PatientModelManager patientModelManager= new PatientModelManager();
            bool isDeleted = patientModelManager.DeletePatient(id);
            if (isDeleted == true)
            {
                return RedirectToAction("DisplayPatients");
            }
            else
            {
                return View();
            }
        }
    }
}
