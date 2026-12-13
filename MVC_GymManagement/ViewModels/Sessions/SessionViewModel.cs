namespace MVC_GymManagement.ViewModels.Sessions
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = default!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string TrainerName { get; set; } = default!;

        // Calculated, not stored
        public string Status => StartDate > DateTime.Now ? "Upcoming" :
                                EndDate > DateTime.Now ? "Ongoing" :
                                "Completed";
    }
}
