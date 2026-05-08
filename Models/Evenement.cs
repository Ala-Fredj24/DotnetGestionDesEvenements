using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.General;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDesEvenements.Models
{
    public class Evenement
    {
        public int Id { get; set; }
        public string Titre { get; set; }
        public string Categorie { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public string Localisation { get; set; }
        public int PlacesDisponible { get; set; }
        public string UserId { get; set; }
        //[ForeignKey("UserId")]
        public ApplicationUser User { get; set; }
    }
}
