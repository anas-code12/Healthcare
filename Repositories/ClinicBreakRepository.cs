using Healthcare.Models;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Repositories;

public class ClinicBreakRepository : GenericRepository<ClinicBreak>, IClinicBreakRepository
{
    public ClinicBreakRepository(HealthcareSystemContext context) : base(context)
    {
    }

    public async Task<ClinicBreak?> GetDoctorBreakAsync(int clinicId, int doctorId, TimeOnly breakTime)
    {
        return await _dbSet
            .Include(b => b.Clinic)
            .FirstOrDefaultAsync(b => b.ClinicId == clinicId
                                   && b.Clinic.DoctorId == doctorId
                                   && b.BreakTime == breakTime);
    }
}