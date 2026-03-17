using System.Web.Mvc;
using Sitecore.Mvc.Controllers;
using Sitecore.Data.Items;

namespace Demo.Feature.Controllers
{
    public class NavigationController : SitecoreController
    {
        public ActionResult Menu()
        {
            var item = Sitecore.Context.Item;
            return View(item);
        }
    }
}