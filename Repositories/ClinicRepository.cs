using Healthcare.Models;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Repositories;

public class ClinicRepository : GenericRepository<Clinic>, IClinicRepository
{
    public ClinicRepository(HealthcareSystemContext context) : base(context)
    {
    }

    public async Task<List<Clinic>> GetDoctorClinicsWithDetailsAsync(int doctorId)
    {
        return await _dbSet
            .Where(c => c.DoctorId == doctorId)
            .Include(c => c.Breaks)
            .Include(c => c.Doctor)
            .ToListAsync();
    }

    public async Task<Clinic?> GetDoctorClinicWithDetailsAsync(int clinicId, int doctorId)
    {
        return await _dbSet
            .Include(c => c.Breaks)
            .Include(c => c.Doctor)
            .FirstOrDefaultAsync(c => c.ClinicId == clinicId && c.DoctorId == doctorId);
    }

    public async Task<Clinic?> GetDoctorClinicAsync(int clinicId, int doctorId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(c => c.ClinicId == clinicId && c.DoctorId == doctorId);
    }

    public async Task<List<Clinic>> GetDoctorScheduledClinicsAsync(int doctorId, int? excludeClinicId)
    {
        return await _dbSet
            .Where(c => c.DoctorId == doctorId
                     && c.WorkingDays != null
                     && c.WorkStartTime != null
                     && c.WorkEndTime != null
                     && (excludeClinicId == null || c.ClinicId != excludeClinicId))
            .ToListAsync();
    }
}