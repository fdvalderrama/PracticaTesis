using PracticaTesis.BusinessLogic;
using PracticaTesis.DTO_s;
using PracticaTesis.Models;
using PracticaTesis.Repositories;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace PracticaTesis.Controllers
{
    public class ProductController : ApiController
    {
        // GET: Product
        private readonly ProductService productService;

        public ProductController()
        {
            productService = new ProductService();    
        }


        public IHttpActionResult Get()
        {
            var products = productService.GetProducts();
            return Ok(products);
        }

        public IHttpActionResult Get(int id)
        {
            var producto = productService.GetProductById(id);
            if (producto == null) return NotFound();
            
            return Ok(producto);
        }

        [HttpGet]
        [Route("api/product/activos")]
        public IHttpActionResult ObtenerProductosActivos()
        {
            var products = productService.GetActiveProducts();
            return Ok(products);
        }

        public IHttpActionResult Post([FromBody] ProductCreateRequest product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                productService.CreateProduct(product);
                return Ok();
            }
        }
    }
}