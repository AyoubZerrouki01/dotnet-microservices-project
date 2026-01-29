using LaboProject.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

public class Equipe
{
    [Key]
    public long Id { get; set; }

    [Required]
    public string Nom { get; set; }

    public string Specialite { get; set; }

    [ForeignKey("Laboratoire")]
    public long LaboratoireId { get; set; }

    [BindNever] 
    public Laboratoire Laboratoire { get; set; }
}
