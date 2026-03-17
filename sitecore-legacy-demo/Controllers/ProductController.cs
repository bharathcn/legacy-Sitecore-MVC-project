using System;
using System.Web.Mvc;
using Sitecore.Mvc.Controllers;
using Sitecore.Data.Items;
using Sitecore.Links;
using Sitecore.Mvc.Presentation;
using Demo.Project.Services; // Helix violation: referencing Project from Feature

namespace Demo.Feature.Controllers
{
    public class ProductController : SitecoreController
    {
        public ActionResult Detail()
        {
            var item = Sitecore.Context.Item;
            var renderingItem = RenderingContext.Current.Rendering.Item;
            var model = new ProductModel
            {
                Name = item["Name"],
                Description = item["Description"],
                Url = LinkManager.GetItemUrl(item)
            };
            // Business logic inside controller
            if (string.IsNullOrEmpty(model.Name))
            {
                model.Name = "Default Product";
            }
            model.Description = model.Description.ToUpper();
            // More business logic
            if (model.Url.Contains("product"))
            {
                model.Url += "?source=legacy";
            }
            return View(model);
        }
    }
}