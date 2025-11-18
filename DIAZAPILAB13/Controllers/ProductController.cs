using Microsoft.AspNetCore.Mvc;
using DIAZAPILAB13.Models;
using DIAZAPILAB13.Request;
using DIAZAPILAB13.Response;

namespace DIAZAPILAB13.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductsCustomController : ControllerBase
    {
        private readonly StoreContext _context;

        public ProductsCustomController(StoreContext context)
        {
            _context = context;
        }

        // GET: Listado completo
        [HttpGet]
        public IEnumerable<ProductResponse> GetAll()
        {
            var products = _context.Products.ToList();

            var response = products.Select(p => new ProductResponse
            {
                ProductID = p.ProductID,
                Name = p.Name,
                Price = p.Price,
                Active = p.Active
            }).ToList();

            return response;
        }

        // GET: Buscar por ID
        [HttpGet]
        public ProductResponse GetById(int id)
        {
            var product = _context.Products.FirstOrDefault(x => x.ProductID == id);

            if (product == null)
                return null;

            return new ProductResponse
            {
                ProductID = product.ProductID,
                Name = product.Name,
                Price = product.Price,
                Active = product.Active
            };
        }

        // GET: Buscar por nombre
        [HttpGet]
        public IEnumerable<ProductResponse> GetByName(string name)
        {
            var query = _context.Products.Where(x => x.Name.Contains(name)).ToList();

            var response = query.Select(p => new ProductResponse
            {
                ProductID = p.ProductID,
                Name = p.Name,
                Price = p.Price,
                Active = p.Active
            }).ToList();

            return response;
        }

        // POST: Insertar producto
        [HttpPost]
        public string Insert(ProductRequestInsert request)
        {
            try
            {
                var product = new Product
                {
                    Name = request.Name,
                    Price = request.Price,
                    Active = true
                };

                _context.Products.Add(product);
                _context.SaveChanges();

                return "Registro Exitoso";
            }
            catch
            {
                return "Error comunicarse con el Admin";
            }
        }

        // POST: Actualizar producto
        [HttpPost]
        public string Update(ProductRequestUpdate request)
        {
            try
            {
                var entity = _context.Products.FirstOrDefault(x => x.ProductID == request.ProductID);

                if (entity == null)
                    return "Producto no encontrado";

                entity.Name = request.Name;
                entity.Price = request.Price;

                _context.SaveChanges();

                return "Actualización Exitosa";
            }
            catch
            {
                return "Error comunicarse con el Admin";
            }
        }

        // POST: Eliminación lógica
        [HttpPost]
        public string Delete(int id)
        {
            try
            {
                var entity = _context.Products.FirstOrDefault(x => x.ProductID == id);

                if (entity == null)
                    return "Producto no encontrado";

                entity.Active = false;

                _context.SaveChanges();

                return "Eliminación Exitosa";
            }
            catch
            {
                return "Error comunicarse con el Admin";
            }
        }
    }
}
