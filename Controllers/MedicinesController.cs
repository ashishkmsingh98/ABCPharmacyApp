using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;

namespace ABCPharmacyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicinesController : ControllerBase
    {
        private readonly string _filePath = Path.Combine(Directory.GetCurrentDirectory(), "medicines.json");

        private List<Medicine> ReadFromJson()
        {
            if (!System.IO.File.Exists(_filePath))
            {
                var initialData = new List<Medicine>
                {
                    new Medicine { FullName = "Paracetamol", Notes = "Take after food", ExpiryDate = DateTime.Now.AddDays(15), Quantity = 50, Price = 10.50m, Brand = "GSK" },
                    new Medicine { FullName = "Amoxicillin", Notes = "Antibiotic", ExpiryDate = DateTime.Now.AddDays(60), Quantity = 5, Price = 45.00m, Brand = "Pfizer" }
                };
                WriteToJson(initialData);
                return initialData;
            }

            var json = System.IO.File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Medicine>>(json) ?? new List<Medicine>();
        }

        private void WriteToJson(List<Medicine> medicines)
        {
            var json = JsonSerializer.Serialize(medicines, new JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(_filePath, json);
        }

        [HttpGet]
        public ActionResult<IEnumerable<Medicine>> GetMedicines()
        {
            return Ok(ReadFromJson());
        }

        [HttpPost]
        public IActionResult AddMedicine([FromBody] Medicine medicine)
        {
            if (medicine == null) return BadRequest("Invalid data");

            var medicines = ReadFromJson();
            medicine.Id = Guid.NewGuid(); 
            medicines.Add(medicine);
            WriteToJson(medicines);

            return CreatedAtAction(nameof(GetMedicines), new { id = medicine.Id }, medicine);
        }
    }
}