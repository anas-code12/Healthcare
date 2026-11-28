using Healthcare.Models;

namespace Healthcare.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly HealthcareSystemContext _context;

    public IClinicRepository Clinics { get; }
    public IClinicBreakRepository ClinicBreaks { get; }

    public UnitOfWork(HealthcareSystemContext context)
    {
        _context = context;
        Clinics = new ClinicRepository(context);
        ClinicBreaks = new ClinicBreakRepository(context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}