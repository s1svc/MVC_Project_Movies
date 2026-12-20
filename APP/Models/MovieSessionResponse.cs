using System.ComponentModel;

namespace APP.Models
{
    // One row of the Temp Movies list (guide's UserSessionResponse).
    public class MovieSessionResponse
    {
        public int AuthenticatedUserId { get; set; }

        public int MovieId { get; set; }

        [DisplayName("Movie Name")]
        public string MovieName { get; set; }

        // Used for the minimum, maximum and average calculations.
        public decimal TotalRevenue { get; set; }

        [DisplayName("Total Revenue")]
        public string TotalRevenueText { get; set; }
    }
}
