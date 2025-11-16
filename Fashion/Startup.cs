using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Fashion.Startup))]
namespace Fashion
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
