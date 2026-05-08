using System.ComponentModel.DataAnnotations;
namespace DemoComponentes.Models
{
    public class LoginClase
    {
        [Required (ErrorMessage = "Debes ingresar un nombre de usuario.")]
        public string usuario { get; set; }

        [Required(ErrorMessage = "Debes ingresar una contraseña.")]
        public string password { get; set; }
    }
}
