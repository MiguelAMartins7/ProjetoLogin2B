using System.ComponentModel.DataAnnotations;

namespace ProjetoLogin2B.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage ="Informe o email")]
        [EmailAddress(ErrorMessage ="Email Inválido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage ="Informe a Senha")]
        [DataType(DataType.Password)]
        public string Senha { get; set; } = string.Empty;
    }
}
