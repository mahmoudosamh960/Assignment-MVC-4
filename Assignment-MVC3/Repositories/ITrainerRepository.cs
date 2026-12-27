using Assignment_MVC3.Models;

namespace Assignment_MVC3.Repositories
{
    public interface ITrainerRepository
    {
        IEnumerable<Trainer> GetAll();

        Trainer? GetById(int id);

        void Add(Trainer trainer);

        void Update(Trainer trainer);

        void Delete(Trainer trainer);

        bool EmailExists(string email, int? excludeId = null);

        bool PhoneExists(string phone, int? excludeId = null);

        bool HasSessions(int trainerId);
    }
}

