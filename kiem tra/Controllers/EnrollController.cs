using kiem_tra.Data;
using kiem_tra.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace kiem_tra.Controllers
{
    [Authorize(Roles = "STUDENT")]
    [Route("enroll")]
    public class EnrollController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EnrollController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost("enroll-course")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnrollCourse(int courseId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // Check if already enrolled
            var existingEnrollment = _context.Enrollments.FirstOrDefault(e => e.CourseId == courseId && e.UserId == user.Id);
            if (existingEnrollment == null)
            {
                var enrollment = new Enrollment
                {
                    CourseId = courseId,
                    UserId = user.Id,
                    EnrollDate = DateTime.Now
                };
                _context.Enrollments.Add(enrollment);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("MyCourses", "Home");
        }

        [HttpPost("unenroll-course")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnenrollCourse(int enrollmentId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var enrollment = await _context.Enrollments.FindAsync(enrollmentId);
            if (enrollment != null && enrollment.UserId == user.Id) // Ensure user owns enrollment
            {
                _context.Enrollments.Remove(enrollment);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("MyCourses", "Home");
        }
    }
}