using System.ComponentModel.DataAnnotations;

namespace Sifc.AccountSvc.Api.Controllers.DemandeCreationAccounts;

public class CreateDemandeAccountPersonneMoralCommunalRequest
{
    [Required(ErrorMessage = "Le nom du représentant est obligatoire")]
    public string NomRepresentant { get; set; }

    [Required(ErrorMessage = "Le prénom du représentant est obligatoire")]
    public string PrenomRepresentant { get; set; }

    [Required(ErrorMessage = "La dénomination est obligatoire")]
    public string Denomination { get; set; }

    [Required(ErrorMessage = "Le siège social est obligatoire")]
    public string SiegeSocial { get; set; }

    [Required(ErrorMessage = "Le numéro d'identification est obligatoire")]
    public string NumeroIdentification { get; set; }

    [Required(ErrorMessage = "La date de création est obligatoire")]
    public DateTimeOffset DateCreation { get; set; }

    [Required(ErrorMessage = "Le numéro de téléphone est obligatoire")]
    [Phone(ErrorMessage = "Le format du numéro de téléphone est invalide")]
    public string Telephone { get; set; }

    [Required(ErrorMessage = "L'adresse email est obligatoire")]
    [EmailAddress(ErrorMessage = "Le format de l'adresse email est invalide")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Le type d'identification est obligatoire")]
    public string TypeIdentification { get; set; }

    [Required(ErrorMessage = "Le type de personne morale est obligatoire")]
    public string TypePersonneMorale { get; set; }
}