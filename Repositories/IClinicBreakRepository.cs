using Healthcare.Models;

namespace Healthcare.Repositories;

public interface IClinicBreakRepository : IGenericRepository<ClinicBreak>
{
    Task<ClinicBreak?> GetDoctorBreakAsync(int clinicId, int doctorId, TimeOnly breakTime);
}