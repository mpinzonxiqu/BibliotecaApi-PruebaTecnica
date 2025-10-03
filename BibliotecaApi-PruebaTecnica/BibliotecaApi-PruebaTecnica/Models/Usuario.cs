using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;


namespace BibliotecaMVC.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public ICollection<Publicacion> Publicaciones { get; set; }
    }
}
