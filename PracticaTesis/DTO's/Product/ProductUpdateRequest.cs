using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PracticaTesis.DTO_s.Product
{
    public class ProductUpdateRequest : ProductCreateRequest
    {
        [Required(ErrorMessage = "Id del producto requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "Id invalido")]
        public int Id { get; set; }
    }
}