using Microsoft.AspNetCore.Mvc;
using DIAZAPILAB13.Models;
using DIAZAPILAB13.Request;
using DIAZAPILAB13.Response;

namespace DIAZAPILAB13.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CustomerCustomController : ControllerBase
    {
        private readonly StoreContext _context;

        public CustomerCustomController(StoreContext context)
        {
            _context = context;
        }

        // GET ALL → CustomerResponse
        [HttpGet]
        public IEnumerable<CustomerResponse> GetAll()
        {
            var customers = _context.Customers.ToList();

            var response = customers.Select(c => new CustomerResponse
            {
                Id = c.CustomerID,
                FirstName = c.FirstName,
                LastName = c.LastName,
                DocumentNumber = c.DocumentNumber
            }).ToList();

            return response;
        }

        // GET Marketing → CustomerResponseV2
        [HttpGet]
        public IEnumerable<CustomerResponseV2> GetSimple()
        {
            var customers = _context.Customers.ToList();

            var response = customers.Select(c => new CustomerResponseV2
            {
                Id = c.CustomerID,
                FirstName = c.FirstName
            }).ToList();

            return response;
        }

        // GET BY NAME → devuelve el modelo
        [HttpGet]
        public IEnumerable<Customer> GetByName(string name)
        {
            var query = _context.Customers
                .Where(x => x.FirstName.Contains(name) || x.LastName.Contains(name));

            return query.ToList();
        }

        // INSERT
        [HttpPost]
        public string Insert(CustomerRequestInsert request)
        {
            try
            {
                // Convert request to model
                var customer = new Customer
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    DocumentNumber = request.DocumentNumber,
                    Active = true
                };

                _context.Customers.Add(customer);
                _context.SaveChanges();

                return "Registro Exitoso";
            }
            catch
            {
                return "Error comunicarse con el Admin";
            }
        }

        // UPDATE
        [HttpPost]
        public string Update(CustomerRequestUpdate request)
        {
            try
            {
                var customer = _context.Customers
                    .FirstOrDefault(x => x.CustomerID == request.Id);

                if (customer == null)
                    return "Cliente no encontrado";

                customer.FirstName = request.FirstName;
                customer.LastName = request.LastName;
                customer.DocumentNumber = request.DocumentNumber;

                _context.SaveChanges();

                return "Actualización Exitosa";
            }
            catch
            {
                return "Error comunicarse con el Admin";
            }
        }

        // DELETE (lógico)
        [HttpPost]
        public string Delete(int id)
        {
            try
            {
                var customer = _context.Customers.FirstOrDefault(x => x.CustomerID == id);

                if (customer == null)
                    return "Cliente no encontrado";

                customer.Active = false;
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
