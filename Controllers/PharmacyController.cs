using CureHospital.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace CureHospital.Controllers
{
    public class PharmacyController : Controller
    {
        private readonly HospitalDbContext _context;

        public PharmacyController(HospitalDbContext context)
        {
            _context = context;
        }

        // 🧭 Dashboard Overview
        public IActionResult PharmacyDashboard()
        {
            var model = new DashboardViewModel
            {
                TotalMedicines = _context.Medicines.Count(),
                ExpiringSoonCount = _context.Medicines.Count(m => m.ExpiryDate <= DateTime.Today.AddDays(30)),
                PatientsVisitedToday = _context.Appointments
                    .Where(a => a.ScheduleDate.Date == DateTime.Today)
                    .Select(a => a.PatientId)
                    .Distinct()
                  .Count()
            };

            return View("~/Views/Pharmacy/PharmacyDashboard.cshtml", model);
        }

        // 📦 Medicine Inventory
        public IActionResult MedicineList()
        {
            var medicines = _context.Medicines.ToList();
            return View("~/Views/Pharmacy/MedicineList.cshtml", medicines);
        }

        // ➕ Add/Edit Medicine Form
        [HttpGet]
        public IActionResult AddOrEditMedicine(int? id)
        {
            if (id == null)
                return View("~/Views/Pharmacy/AddOrEditMedicine.cshtml", new Medicine());

            var medicine = _context.Medicines.Find(id);
            if (medicine == null)
                return NotFound();

            return View("~/Views/Pharmacy/AddOrEditMedicine.cshtml", medicine);
        }

        // 💾 Save Medicine
        [HttpPost]
        public IActionResult SaveMedicine(Medicine medicine)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Pharmacy/AddOrEditMedicine.cshtml", medicine);

            if (medicine.MedicineId == 0)
                _context.Medicines.Add(medicine);
            else
                _context.Medicines.Update(medicine);

            _context.SaveChanges();
            return RedirectToAction("MedicineList");
        }

        // ❌ Delete Medicine
        public IActionResult DeleteMedicine(int id)
        {
            var medicine = _context.Medicines.Find(id);
            if (medicine == null)
                return NotFound();

            _context.Medicines.Remove(medicine);
            _context.SaveChanges();
            return RedirectToAction("MedicineList");
        }

        // 🛒 Cart View
        //public IActionResult Cart()
        //{
        //    var medicines = _context.Medicines.ToList();
        //    return View("~/Views/Pharmacy/Cart.cshtml", medicines);
        //}
        public IActionResult Cart()
        {
            var medicines = _context.Medicines.Where(m => m.QuantityAvailable > 0).ToList();
            var patients = _context.Patients.Include(p => p.User).ToList();
            ViewBag.Patients = patients;
            return View("~/Views/Pharmacy/Cart.cshtml", medicines);
        }


        // 💳 Dispense Selected Medicines
        //[HttpPost]
        //public IActionResult DispenseSelectedMedicines(int[] selectedMedicineIds)
        //{
        //    var pharmacistEmail = HttpContext.Session.GetString("PharmacistEmail");
        //    var pharmacist = _context.Users.FirstOrDefault(u => u.Email == pharmacistEmail);

        //    foreach (var id in selectedMedicineIds)
        //    {
        //        var med = _context.Medicines.Find(id);
        //        if (med != null && med.QuantityAvailable > 0)
        //        {
        //            med.QuantityAvailable -= 1;

        //            var log = new DispenseLog
        //            {
        //                MedicineName = med.MedicineName,
        //                PharmacistName = pharmacist?.Name ?? "Unknown",
        //                DispensedOn = DateTime.Now
        //            };

        //            _context.DispenseLogs.Add(log);
        //        }
        //    }

        //    _context.SaveChanges();
        //    return RedirectToAction("DispenseHistory");
        //}

        // 📜 Dispense History
        public IActionResult DispenseHistory()
        {
            var logs = _context.DispenseLogs.OrderByDescending(l => l.DispensedOn).ToList();
            return View("~/Views/Pharmacy/DispenseHistory.cshtml", logs);
        }

        // 👤 Pharmacist Profile
        public IActionResult PharmacyProfile()
        {
            return View("~/Views/Pharmacy/PharmacyProfile.cshtml");
        }
        //[HttpPost]
        //public IActionResult DispenseSelectedMedicines(int[] selectedMedicineIds, int[] quantities)
        //{
        //    var pharmacistEmail = HttpContext.Session.GetString("PharmacistEmail");
        //    var pharmacist = _context.Users.FirstOrDefault(u => u.Email == pharmacistEmail);

        //    for (int i = 0; i < selectedMedicineIds.Length; i++)
        //    {
        //        var id = selectedMedicineIds[i];
        //        var qty = quantities[i];

        //        var med = _context.Medicines.Find(id);
        //        if (med != null && med.QuantityAvailable >= qty)
        //        {
        //            med.QuantityAvailable -= qty;

        //            var log = new DispenseLog
        //            {
        //                MedicineName = med.MedicineName,
        //                PharmacistName = pharmacist?.Name ?? "Unknown",
        //                DispensedOn = DateTime.Now
        //            };

        //            _context.DispenseLogs.Add(log);
        //        }
        //    }

        //    _context.SaveChanges();
        //    return RedirectToAction("DispenseHistory");
        //}
        //[HttpPost]
        //public IActionResult DispenseSelectedMedicines(int[] selectedMedicineIds, int[] quantities, string paymentMethod)
        //{
        //    var pharmacistEmail = HttpContext.Session.GetString("PharmacistEmail");
        //    var pharmacist = _context.Users.FirstOrDefault(u => u.Email == pharmacistEmail);
        //    var patientId = 1; // Replace with actual patient ID logic
        //    decimal totalAmount = 0;

        //    for (int i = 0; i < selectedMedicineIds.Length; i++)
        //    {
        //        var id = selectedMedicineIds[i];
        //        var qty = quantities[i];
        //        var med = _context.Medicines.Find(id);

        //        if (med != null && med.QuantityAvailable >= qty)
        //        {
        //            med.QuantityAvailable -= qty;
        //            totalAmount += med.UnitPrice * qty;

        //            var log = new DispenseLog
        //            {
        //                MedicineName = med.MedicineName,
        //                PharmacistName = pharmacist?.Name ?? "Unknown",
        //                DispensedOn = DateTime.Now
        //            };

        //            _context.DispenseLogs.Add(log);
        //        }
        //    }

        //    var bill = new BillingSection
        //    {
        //        PatientId = patientId,
        //        BillType = BillType.Pharmacy.ToString(),
        //        PaymentMethod = paymentMethod,
        //        PayStatus = PayStatus.Paid.ToString(),
        //        Amount = totalAmount,
        //        BillDate = DateTime.Now
        //    };

        //    _context.BillingSections.Add(bill);
        //    _context.SaveChanges();

        //    return RedirectToAction("DispenseHistory");
        //}

        [HttpPost]
        public IActionResult DispenseSelectedMedicines(int patientId, int[] selectedMedicineIds, int[] quantities, string paymentMethod)
        {
            var patient = _context.Patients.Include(p => p.User).FirstOrDefault(p => p.PatientId == patientId);
            if (patient == null)
                return BadRequest("Patient not found.");

            decimal totalAmount = 0;

            for (int i = 0; i < selectedMedicineIds.Length; i++)
            {
                var id = selectedMedicineIds[i];
                var qty = quantities[i];
                var med = _context.Medicines.Find(id);

                if (med != null && med.QuantityAvailable >= qty)
                {
                    med.QuantityAvailable -= qty;
                    totalAmount += med.UnitPrice * qty;

                    var log = new DispenseLog
                    {
                        MedicineName = med.MedicineName,
                        PharmacistName = "raju", // Replace with actual pharmacist name if needed
                        DispensedOn = DateTime.Now
                    };

                    _context.DispenseLogs.Add(log);
                }
            }

            var bill = new BillingSection
            {
                PatientId = patient.PatientId,
                //i need to correct this line
                //PatientName = patient.User?.Name ?? "Unknown",
                BillType = BillType.Pharmacy.ToString(),
                PaymentMethod = paymentMethod,
                PayStatus = PayStatus.Paid.ToString(),
                Amount = totalAmount,
                BillDate = DateTime.Now
            };

            _context.BillingSections.Add(bill);
            _context.SaveChanges();

            return RedirectToAction("DispenseHistory");
        }





    }
}
