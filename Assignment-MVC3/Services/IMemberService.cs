using Assignment_MVC3.ViewModels.Members;

namespace Assignment_MVC3.Services
{
    public interface IMemberService
    {
        IEnumerable<MemberViewModel> GetAll();

        MemberDetailsViewModel? GetMemberDetails(int id);

        UpdateMemberViewModel? GetForEdit(int id);

        string? Create(CreateMemberViewModel model);

        string? Update(int id, UpdateMemberViewModel model);

        string? Delete(int id);
    }
}

