using SalesRepresentative.Domain.Entities;

namespace SalesRepresentative.Infrastructure.Repositories.Interfaces;

/// <summary>Defines persistence operations for enrollment requests.</summary>
public interface IEnrollmentRepository : IRepository<EnrollmentRecord>
{
}
