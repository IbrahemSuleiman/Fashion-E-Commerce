using System.Data.Entity;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.ComponentModel;
using System;

namespace Fashion.Models
{
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit http://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    public class ApplicationUser : IdentityUser
    {
        [DisplayName("User Role")]
        public string UserRole { get; set; }
        [DisplayName("Registration date")]
        public DateTime RegistrationDate { get; set; }
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            // Add custom user claims here
            return userIdentity;
        }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("DefaultConnection", throwIfV1Schema: false)
        {
        }

        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }

        public System.Data.Entity.DbSet<Fashion.Models.RolesViewModel> RolesViewModels { get; set; }
        public System.Data.Entity.DbSet<Fashion.Models.Visitor> Visitors { get; set; }

        public System.Data.Entity.DbSet<Fashion.Models.Company> Companies { get; set; }

        public System.Data.Entity.DbSet<Fashion.Models.Fashionest> Fashionests { get; set; }

        public System.Data.Entity.DbSet<Fashion.Models.Tailor> Tailors { get; set; }

        public System.Data.Entity.DbSet<Fashion.Models.Salesman> Salesmen { get; set; }

        public System.Data.Entity.DbSet<Fashion.Models.MailBox> MailBoxes { get; set; }

        public System.Data.Entity.DbSet<Fashion.Models.PaymentCard> PaymentCards { get; set; }

        public System.Data.Entity.DbSet<Fashion.Models.Transaction> Transactions { get; set; }

        public System.Data.Entity.DbSet<Fashion.Models.Post> Posts { get; set; }

        public System.Data.Entity.DbSet<Fashion.Models.Cart> Carts { get; set; }
    }
}