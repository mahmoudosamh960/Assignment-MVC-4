using Assignment_MVC3.Models;

namespace Assignment_MVC3.Repositories
{
    public interface IPlanRepository
    {
        IEnumerable<Plan> GetAll();

        Plan? GetById(int id);

        void Update(Plan plan);

        bool HasActiveOrUpcomingMemberships(int planId);
    }
}

