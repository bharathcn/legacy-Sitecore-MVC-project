using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Sitecore.Mvc.Controllers;
using Sitecore.Data.Items;

namespace Demo.Feature.Controllers
{
    public class SearchController : SitecoreController
    {
        public ActionResult Results(string query)
        {
            var results = new List<Item>();
            // Simulate search logic with heavy processing
            var root = Sitecore.Context.Database.GetItem("/sitecore/content");
            foreach (var descendant in root.Axes.GetDescendants())
            {
                if (descendant.Name.Contains(query))
                {
                    results.Add(descendant);
                }
            }
            // Heavy logic inside controller
            var processedResults = new List<Item>();
            foreach (var result in results)
            {
                if (result.TemplateName == "Product" || result.TemplateName == "Page")
                {
                    processedResults.Add(result);
                }
            }
            // More conditions and loops
            if (processedResults.Count > 10)
            {
                processedResults = processedResults.Take(10).ToList();
            }
            foreach (var item in processedResults)
            {
                // Simulate additional processing
                var title = item["Title"];
                if (!string.IsNullOrEmpty(title))
                {
                    item["ProcessedTitle"] = title.ToLower();
                }
            }
            return View(processedResults);
        }
    }
}