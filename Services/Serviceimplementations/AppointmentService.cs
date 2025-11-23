using DurdansLite.Models;
using DurdansLite.Repositories.RepositoryInterfaces;
using DurdansLite.Services.ServiceInterfaces;

namespace DurdansLite.Services.Serviceimplementations
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IDoctorAvailabilityRepository _availabilityRepository;

        public AppointmentService(
            IAppointmentRepository appointmentRepository,
            IDoctorAvailabilityRepository availabilityRepository)
        {
            _appointmentRepository = appointmentRepository;
            _availabilityRepository = availabilityRepository;
        }

        public async Task<Appointment> BookAppointmentAsync(Appointment appointment)
        {
            // Business Rule: Appointment must be in the future
            if (appointment.AppointmentDate.Date < DateTime.Today)
            {
                throw new InvalidOperationException("Cannot book appointments in the past.");
            }

            // Business Rule: Check slot availability
            var isAvailable = await _appointmentRepository.IsSlotAvailableAsync(
                appointment.DoctorId,
                appointment.AppointmentDate,
                appointment.AppointmentTime);

            if (!isAvailable)
            {
                throw new InvalidOperationException("This time slot is already booked.");
            }

            appointment.Status = "Scheduled";
            appointment.CreatedDate = DateTime.Now;

            return await _appointmentRepository.AddAsync(appointment);
        }

        public async Task<IEnumerable<TimeSpan>> GetAvailableTimeSlotsAsync(
            int doctorId, int hospitalId, DateTime date)
        {
            var dayOfWeek = date.DayOfWeek;
            var availability = await _availabilityRepository
                .GetByDoctorAndDayAsync(doctorId, hospitalId, dayOfWeek);

            if (availability == null || !availability.IsActive)
                return new List<TimeSpan>();

            var slots = new List<TimeSpan>();
            var currentTime = availability.StartTime;

            while (currentTime < availability.EndTime)
            {
                var isAvailable = await _appointmentRepository
                    .IsSlotAvailableAsync(doctorId, date, currentTime);

                if (isAvailable)
                    slots.Add(currentTime);

                currentTime = currentTime.Add(TimeSpan.FromMinutes(availability.SlotDurationMinutes));
            }

            return slots;
        }

        public async Task<bool> CancelAppointmentAsync(int appointmentId)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
            if (appointment == null) return false;

            appointment.Status = "Cancelled";
            appointment.ModifiedDate = DateTime.Now;
            await _appointmentRepository.UpdateAsync(appointment);

            return true;
        }

        public async Task<Appointment> RescheduleAppointmentAsync(
            int appointmentId, DateTime newDate, TimeSpan newTime)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
            if (appointment == null)
                throw new InvalidOperationException("Appointment not found.");

            var isAvailable = await _appointmentRepository
                .IsSlotAvailableAsync(appointment.DoctorId, newDate, newTime);

            if (!isAvailable)
                throw new InvalidOperationException("New time slot is not available.");

            appointment.AppointmentDate = newDate;
            appointment.AppointmentTime = newTime;
            appointment.ModifiedDate = DateTime.Now;

            return await _appointmentRepository.UpdateAsync(appointment);
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsByDoctorAsync(int doctorId, DateTime date)
        {
            return await _appointmentRepository.GetByDoctorAsync(doctorId, date);
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsByPatientAsync(int patientId)
        {
            return await _appointmentRepository.GetByPatientAsync(patientId);
        }

        public async Task<IEnumerable<Appointment>> GetUpcomingAppointmentsAsync()
        {
            return await _appointmentRepository.GetUpcomingAppointmentsAsync();
        }
    }
}
