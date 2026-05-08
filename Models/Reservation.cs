namespace GestionDesEvenements.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public int EvenementId { get; set; }
        public Evenement Evenement { get; set; }

        public string? UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int NbPlaces { get; set; }
    }
}
