using System.Collections.Generic;
using System.Web.Mvc;
using Sitecore.Mvc.Controllers;
using Sitecore.Data.Items;
using Sitecore.Resources.Media;

namespace Demo.Feature.Controllers
{
    public class CarouselController : SitecoreController
    {
        public ActionResult Carousel()
        {
            var item = Sitecore.Context.Item;
            var models = new List<BannerModel>();
            foreach (var child in item.Children)
            {
                models.Add(new BannerModel
                {
                    Title = child["Title"],
                    Description = child["Description"],
                    ImageUrl = MediaManager.GetMediaUrl(child.Fields["Image"].Item)
                });
            }
            // Additional processing loop
            foreach (var model in models)
            {
                if (string.IsNullOrEmpty(model.Title))
                {
                    model.Title = "Default Title";
                }
            }
            var carouselModel = new CarouselModel { Items = models };
            return View(carouselModel);
        }
    }
}