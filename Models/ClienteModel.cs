using Microsoft.AspNetCore.Cors;
using System.ComponentModel.DataAnnotations;

namespace Clientes_Web.Models
{
    public class ClienteModel
    {
        public int Id { get; set; }
        [Display (Name ="Numero de cedula o ruc")]
        [Required (ErrorMessage ="El campo es requerido")]
        [MaxLength (13, ErrorMessage ="Se puede ingresar hasta 13 digitos")]
        public string RucCed { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Apellido { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Direccion { get; set; }
        public string Celular { get; set; }
        public string Correo { get; set; }
    }
}
