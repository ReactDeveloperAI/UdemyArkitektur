using Arkitektur.WebUI.DTOs.AppointmentDtos;
using Arkitektur.WebUI.Services.AppointmentServices;
using Microsoft.AspNetCore.Mvc;

namespace Arkitektur.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AppointmentController(IAppointmentService _appointmentService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var response = await _appointmentService.GetAllAsync();
            return View(response.Data);
        }

        public IActionResult CreateAppointment()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppointment(CreateAppointmentDto AppointmentDto)
        {
            await _appointmentService.CreateAsync(AppointmentDto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> EditAppointment(int id)
        {
            var response = await _appointmentService.GetByIdAsync(id);
            return View(response.Data);
        }

        [HttpPost]
        public async Task<IActionResult> EditAppointment(UpdateAppointmentDto AppointmentDto)
        {
            await _appointmentService.UpdateAsync(AppointmentDto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DeleteAppointment(int id)
        {
            await _appointmentService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
