using PracticaTesis.DTO_s;
using PracticaTesis.Models;
using PracticaTesis.Repositories;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PracticaTesis.BusinessLogic
{
    public class ProductService
    {

        public IEnumerable<Products> GetProducts()
        {
            return new ProductRepository("sp_getProducts").GetProducts();
        }

        public Products GetProductById(int id)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("ProductId", id)
            };
            return new ProductRepository("sp_getProductById", parameters).GetProductById();
        }

        public Products CreateProduct(ProductCreateRequest product)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("Name", product.Name),
                new SqlParameter("Price", product.Price)
            };
            int newId =  new ProductRepository("sp_addProduct", parameters).AddProduct();
            return GetProductById(newId);
        }

        public List<Products> GetActiveProducts()
        {
            return new ProductRepository("sp_getActiveProducts").GetActiveProducts();
        }
    }
}