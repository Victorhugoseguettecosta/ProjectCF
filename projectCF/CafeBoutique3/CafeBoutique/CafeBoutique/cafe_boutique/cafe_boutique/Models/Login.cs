using System.ComponentModel.DataAnnotations;

namespace cafe_boutique.Models
{
    public class Login
    {
        [Display(Name = "Email:")]
        public string Email { get; set; }

        [Display(Name = "Senha:")]
        public string Senha { get; set; }

        [Display(Name = "CPF:")]
        public Int64 CPF { get; set; }

        [Display(Name = "Genero:")]
        public string Genero { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Data de Nascimento:")]
        public int Data_Nasc { get; set; }

        [Display(Name = "Telefone:")]
        public int Tel { get; set; }
    }
}
