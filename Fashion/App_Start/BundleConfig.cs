using System.Web;
using System.Web.Optimization;

namespace Fashion
{
    public class BundleConfig
    {
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js",
                      "~/Scripts/respond.js"));

            bundles.Add(new ScriptBundle("~/style/js").Include(
                      "~/style/js/jquery-3.3.1.min.js",
                      "~/style/js/bootstrap.min.js",
                      "~/style/js/jquery.nice-select.min.js",
                      "~/style/js/jquery.nicescroll.min.js",
                      "~/style/js/jquery.magnific-popup.min.js",
                      "~/style/js/jquery.countdown.min.js",
                      "~/style/js/jquery.slicknav.js",
                      "~/style/js/mixitup.min.js",
                      "~/style/js/owl.carousel.min.js",
                      "~/style/js/main.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/site.css"));

            bundles.Add(new StyleBundle("~/style/css").Include(
                      "~/style/css/bootstrap.min.css",                      
                      "~/style/css/elegant-icons.css",
                      "~/style/css/magnific-popup.css",
                      "~/style/css/nice-select.css",
                      "~/style/css/owl.carousel.min.css",
                      "~/style/css/slicknav.min.css",
                      "~/style/css/style.css",
                      "~/style/css/Glyphs_bootstrap.min.css",
                      "~/Content/font-awesome.min.css"));
        }
    }
}
