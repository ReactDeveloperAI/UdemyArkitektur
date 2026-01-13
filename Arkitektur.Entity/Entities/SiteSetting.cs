using Arkitektur.Entity.Entities.Common;

namespace Arkitektur.Entity.Entities;

public class SiteSetting : BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string LogoUrl { get; set; }
    public string FaviconUrl { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string Address { get; set; }
}
