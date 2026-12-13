using ePointmentServer.Domain.Entities;
using ePointmentServer.Domain.Repositories;
using ePointmentServer.Infrastructure.Context;
using GenericRepository;

namespace ePointmentServer.Infrastructure.Repositories
{//bu kısmda domain katmanında yaptığımz  doktor patient appointment interfacelerinin  classlarını yazdık 
    internal sealed class DoctorRepository : Repository<Doctor, ApplicationDbContext>, IDoctorRepository
    {
        public DoctorRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
