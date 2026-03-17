using Sitecore.Pipelines.HttpRequest;

namespace Demo.Feature.Pipelines
{
    public class CustomResolver : HttpRequestProcessor
    {
        public override void Process(HttpRequestArgs args)
        {
            // Custom processing logic
            // Simulate some work
        }
    }
}