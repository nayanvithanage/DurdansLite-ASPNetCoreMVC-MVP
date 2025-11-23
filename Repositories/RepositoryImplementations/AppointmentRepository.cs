using DurdansLite.Data;
using DurdansLite.Models;
using DurdansLite.Repositories.RepositoryInterfaces;
using Microsoft.EntityFrameworkCore;

namespace DurdansLite.Repositories.RepositoryImplementations
{
    public class AppointmentRepository : Repository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Appointment>> GetByDoctorAsync(int doctorId, DateTime date)
        {
            return await _dbSet
                .Include(a => a.Patient)
                .Include(a => a.Hospital)
                .Where(a => a.DoctorId == doctorId && a.AppointmentDate.Date == date.Date)
                .OrderBy(a => a.AppointmentTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<Appointment>> GetByPatientAsync(int patientId)
        {
            return await _dbSet
                .Include(a => a.Doctor)
                .Include(a => a.Hospital)
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<bool> IsSlotAvailableAsync(int doctorId, DateTime date, TimeSpan time)
        {
            var exists = await _dbSet
                .AnyAsync(a => a.DoctorId == doctorId
                    && a.AppointmentDate.Date == date.Date
                    && a.AppointmentTime == time
                    && a.Status != "Cancelled");

            return !exists;
        }

        public async Task<IEnumerable<Appointment>> GetUpcomingAppointmentsAsync()
        {
            var today = DateTime.Today;
            return await _dbSet
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Hospital)
                .Where(a => a.AppointmentDate >= today && a.Status == "Scheduled")
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.AppointmentTime)
                .ToListAsync();
        }
    }
}
