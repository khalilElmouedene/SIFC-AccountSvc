using System.ComponentModel.DataAnnotations;

namespace Sifc.AccountSvc.Api.Controllers.DemandeCreationAccounts;

public class CreateDemandeAccountPersonnePhysiqueCommunalRequest
{
    [Required(ErrorMessage = "Le nom est obligatoire")]
    public string Nom { get; set; }

    [Required(ErrorMessage = "Le prénom est obligatoire")]
    public string Prenom { get; set; }

    [Required(ErrorMessage = "Le CIN est obligatoire")]
    public string Cin { get; set; }

    [Required(ErrorMessage = "La date de naissance est obligatoire")]
    public DateTimeOffset DateNaissance { get; set; }

    [Required(ErrorMessage = "Le lieu de naissance est obligatoire")]
    public string LieuNaissance { get; set; }

    [Required(ErrorMessage = "Le sexe est obligatoire")]
    public string Sexe { get; set; }

    [Required(ErrorMessage = "Le numéro de téléphone est obligatoire")]
    [Phone(ErrorMessage = "Le format du numéro de téléphone est invalide")]
    public string Telephone { get; set; }

    [Required(ErrorMessage = "L'adresse email est obligatoire")]
    [EmailAddress(ErrorMessage = "Le format de l'adresse email est invalide")]
    public string Email { get; set; }
}
