using Assignment_MVC3.ViewModels.Trainers;

namespace Assignment_MVC3.Services
{
    public interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetAll();

        TrainerDetailsViewModel? GetDetails(int id);

        UpdateTrainerViewModel? GetForEdit(int id);

        string? Create(CreateTrainerViewModel model);

        string? Update(int id, UpdateTrainerViewModel model);

        string? Delete(int id);
    }
}

