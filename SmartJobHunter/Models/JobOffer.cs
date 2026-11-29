namespace SmartJobHunter.Models
{
    public class JobOffer
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Company { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }

        // Змінюємо int на double
        public double Score { get; set; }

        public string Url { get; set; }
    }
}