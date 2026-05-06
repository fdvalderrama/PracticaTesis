using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PracticaTesis.DTO_s
{
    public class ProductCreateRequest
    {
        [Required(ErrorMessage = "Nombre del producto requerido")]
        [StringLength(100, MinimumLength =3, ErrorMessage = "El nombre debe de tener entre 2 a 100 caracteres")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Precio del producto requerido")]
        [Range(0.01, 10000000.00, ErrorMessage = "El precio debe de estar entre $0.01 y $10000000.00")]
        public decimal Price { get; set; }
    }
}