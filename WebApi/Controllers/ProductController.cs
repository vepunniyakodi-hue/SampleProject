using System;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using BusinessEntities;
using Core.Services.Products;
using WebApi.Models.Products;

namespace WebApi.Controllers
{
    [RoutePrefix("products")]
    public class ProductController : BaseApiController
    {
        private readonly ICreateProductService _createProductService;
        private readonly IDeleteProductService _deleteProductService;
        private readonly IGetProductService _getProductService;
        private readonly IUpdateProductService _updateProductService;

        public ProductController(
            ICreateProductService createProductService,
            IDeleteProductService deleteProductService,
            IGetProductService getProductService,
            IUpdateProductService updateProductService)
        {
            _createProductService = createProductService;
            _deleteProductService = deleteProductService;
            _getProductService = getProductService;
            _updateProductService = updateProductService;
        }

        [Route("")]
        [HttpPost]
        public HttpResponseMessage CreateProduct([FromBody] ProductModel model)
        {
            var productId = Guid.NewGuid();
            var product = _createProductService.Create(productId, model.Name, model.Description, model.Price, model.StockQuantity, model.Category, model.Tags);
            return Found(new ProductData(product)); // ProductData should include the GUID
        }

        [Route("{productId:guid}")]
        [HttpPut]
        public HttpResponseMessage UpdateProduct(Guid productId, [FromBody] ProductModel model)
        {
            var product = _getProductService.GetProduct(productId);
            if (product == null)
                return DoesNotExist();

            _updateProductService.Update(product, model.Name, model.Description, model.Price, model.StockQuantity, model.Category, model.Tags);
            return Found(new ProductData(product));
        }

        [Route("{productId:guid}")]
        [HttpDelete]
        public HttpResponseMessage DeleteProduct(Guid productId)
        {
            var product = _getProductService.GetProduct(productId);
            if (product == null)
                return DoesNotExist();

            _deleteProductService.Delete(product);
            return Found();
        }

        [Route("{productId:guid}")]
        [HttpGet]
        public HttpResponseMessage GetProduct(Guid productId)
        {
            var product = _getProductService.GetProduct(productId);
            return Found(new ProductData(product));
        }

        [Route("list")]
        [HttpGet]
        public HttpResponseMessage GetAllProducts()
        {
            var products = _getProductService.GetProducts()
                                             .Select(p => new ProductData(p))
                                             .ToList();
            return Found(products);
        }

        [Route("clear")]
        [HttpDelete]
        public HttpResponseMessage DeleteAllProducts()
        {
            _deleteProductService.DeleteAll();
            return Found();
        }
    }
}