using Glass.Mapper.Sc;
using Glass.Mapper.Sc.Web.Mvc;

namespace Demo.Feature.Services
{
    public class ProductService
    {
        private readonly IMvcContext _context;
        public ProductService(IMvcContext context)
        {
            _context = context;
        }
        public ProductModel GetProduct()
        {
            var item = _context.GetContextItem<Sitecore.Data.Items.Item>();
            return item.GlassCast<ProductModel>();
        }
    }
}