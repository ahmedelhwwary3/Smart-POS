using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.UserQuickAccessVariants.DTOs
{
    public class DeleteUserQuickAccessVariantRequest
    {
        public int UserId { get; set; }
        public int VariantId { get; set; }
    }
}
