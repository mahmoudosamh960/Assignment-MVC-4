using Assignment_MVC3.ViewModels.Plans;

namespace Assignment_MVC3.Services
{
    public interface IPlanService
    {
        IEnumerable<PlanViewModel> GetAll();

        UpdatePlanViewModel? GetForEdit(int id);

        bool? Update(int id, UpdatePlanViewModel model);

        string? ToggleStatus(int id);
    }
}

