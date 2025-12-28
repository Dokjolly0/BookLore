using BookLore.API.Interfaces;

namespace BookLore.API.Models.DTOs.Kobo
{
    public class NewEntitlement : IEntitlement
    {
        public required BookEntitlementContainer Entitlement { get; set; }
    }
}
