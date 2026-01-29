using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace LaboProject.Models
{
    public class Laboratoire
    {
        [Key]
        public long Id { get; set; }

        public string Nom { get; set; }

        public string Abrev { get; set; }

        public DateTime Date { get; set; }


        [BindNever] 
        public ICollection<Equipe> Equipes { get; set; } = new List<Equipe>();
    }
}
