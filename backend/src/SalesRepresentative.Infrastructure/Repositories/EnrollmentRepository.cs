using SalesRepresentative.Domain.Entities;
using SalesRepresentative.Infrastructure.Persistence;
using SalesRepresentative.Infrastructure.Repositories.Interfaces;

namespace SalesRepresentative.Infrastructure.Repositories;

internal sealed class EnrollmentRepository(EnrollmentDbContext context)
    : EfRepository<EnrollmentRecord, EnrollmentDbContext>(context), IEnrollmentRepository
{
}
