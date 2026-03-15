using Microsoft.AspNetCore.Mvc;
using PatientWebAPI.Models;

namespace PatientWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        static List<Patient> patients = new List<Patient>()
        {
            new Patient { Id = 1, Name = "Ali", Age = 25, Gender = "Male", Email = "ali@gmail.com" },
            new Patient { Id = 2, Name = "alia", Age = 30, Gender = "Female", Email = "alia@gmail.com" }
        };
        static List<UserLog> logs = new List<UserLog>();
        static int idCounter = 1;

        // Get all patients
        [HttpGet]
        public List<Patient> GetPatients()
        {
            return patients;
        }

        // Add patient
        [HttpPost]
        public string AddPatient(Patient p)
        {
            p.Id = idCounter++;
            patients.Add(p);

            logs.Add(new UserLog
            {
                Action = "Added Patient " + p.Name,
                Time = DateTime.Now
            });

            return "Patient Added Successfully";
        }

        // Search patient
        [HttpGet("search")]
        public List<Patient> Search(string name)
        {
            List<Patient> result = new List<Patient>();

            for (int i = 0; i < patients.Count; i++)
            {
                if (patients[i].Name.Contains(name))
                {
                    result.Add(patients[i]);
                }
            }

            return result;
        }

        // Update patient
        [HttpPut("{id}")]
        public string UpdatePatient(int id, Patient updated)
        {
            for (int i = 0; i < patients.Count; i++)
            {
                if (patients[i].Id == id)
                {
                    patients[i].Name = updated.Name;
                    patients[i].Age = updated.Age;
                    patients[i].Gender = updated.Gender;
                    patients[i].Email = updated.Email;

                    logs.Add(new UserLog
                    {
                        Action = "Updated Patient " + updated.Name,
                        Time = DateTime.Now
                    });

                    return "Patient Updated";
                }
            }

            return "Patient Not Found";
        }

        // Delete patient
        [HttpDelete("{id}")]
        public string DeletePatient(int id)
        {
            for (int i = 0; i < patients.Count; i++)
            {
                if (patients[i].Id == id)
                {
                    logs.Add(new UserLog
                    {
                        Action = "Deleted Patient " + patients[i].Name,
                        Time = DateTime.Now
                    });

                    patients.RemoveAt(i);

                    return "Patient Deleted";
                }
            }

            return "Patient Not Found";
        }

        // View logs
        [HttpGet("logs")]
        public List<UserLog> GetLogs()
        {
            return logs;
        }
    }
}