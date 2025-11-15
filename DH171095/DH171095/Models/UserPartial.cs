using System.ComponentModel.DataAnnotations;
using DH171095.Models.Metadata;

namespace DH171095.Models
{
    [MetadataType(typeof(UserMetadata))]
    public partial class User
    {
    }
}

