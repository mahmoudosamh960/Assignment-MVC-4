using Assignment_MVC3.Models;

namespace Assignment_MVC3.Repositories
{
    public interface IMemberRepository
    {
        IEnumerable<Member> GetAll();

        Member? GetById(int id);

        void Add(Member member);

        void Update(Member member);

        void Delete(Member member);

        bool EmailExists(string email, int? excludeId = null);

        bool PhoneExists(string phone, int? excludeId = null);
    }
}

