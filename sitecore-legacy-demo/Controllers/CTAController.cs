using System.Web.Mvc;
using Sitecore.Mvc.Controllers;
using Sitecore.Data.Items;
using Sitecore.Links;

namespace Demo.Feature.Controllers
{
    public class CTAController : SitecoreController
    {
        public ActionResult CTA()
        {
            var item = Sitecore.Context.Item;
            var model = new CTAModel
            {
                Text = item["Text"],
                Link = LinkManager.GetItemUrl(item.Fields["Link"].Item)
            };
            return View(model);
        }
    }
}