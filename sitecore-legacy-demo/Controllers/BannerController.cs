using System.Web.Mvc;
using Sitecore.Mvc.Controllers;
using Sitecore.Data.Items;
using Sitecore.Resources.Media;

namespace Demo.Feature.Controllers
{
    public class BannerController : SitecoreController
    {
        public ActionResult Banner()
        {
            var item = Sitecore.Context.Item;
            var model = new BannerModel
            {
                Title = item["Title"],
                Description = item["Description"],
                ImageUrl = MediaManager.GetMediaUrl(item.Fields["Image"].Item)
            };
            return View(model);
        }
    }
}