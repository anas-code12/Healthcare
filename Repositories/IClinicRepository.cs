using Healthcare.Models;

namespace Healthcare.Repositories;

public interface IClinicRepository : IGenericRepository<Clinic>
{
    Task<List<Clinic>> GetDoctorClinicsWithDetailsAsync(int doctorId);
    Task<Clinic?> GetDoctorClinicWithDetailsAsync(int clinicId, int doctorId);
    Task<Clinic?> GetDoctorClinicAsync(int clinicId, int doctorId);
    Task<List<Clinic>> GetDoctorScheduledClinicsAsync(int doctorId, int? excludeClinicId);
}