namespace Healthcare.Repositories;

public interface IUnitOfWork
{
    IClinicRepository Clinics { get; }
    IClinicBreakRepository ClinicBreaks { get; }
    Task<int> SaveChangesAsync();
}