using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WebApplication4.Models;

namespace WebApplication4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController: ControllerBase
    {
        public static List<Employe> employes = new List<Employe>()
        {
            new Employe { Id = 1, Name = "John Doe", Position = "Software Engineer" },
            new Employe { Id = 2, Name = "Jane Smith", Position = "Project Manager" },
            new Employe { Id = 3, Name = "Sam Brown", Position = "Designer" }
        };
        [HttpGet]
        public IActionResult GetAllEmployes()
        {
            return Ok(employes);
        }
        [HttpPost]
        public IActionResult AddEmploye(Employe newEmploye)
        {
            employes.Add(newEmploye);
            return Ok(employes);


        }

        [HttpPut("{Id}")]
        public  IActionResult UpdateEmploye(Employe updatedEmploye)
        {
            var employe = employes.FirstOrDefault(e => e.Id == updatedEmploye.Id);
            if (employe != null)
            {
                employe.Name = updatedEmploye.Name;
                employe.Position = updatedEmploye.Position;
            }
            return Ok(employe);
        }
        [HttpDelete("{Id}")]
        public IActionResult DeleteEmploye(int Id)
        {
            var employe = employes.FirstOrDefault(e => e.Id == Id);
            if (employe != null)
            {
                employes.Remove(employe);
            }
            return NoContent();
        }


    }
}