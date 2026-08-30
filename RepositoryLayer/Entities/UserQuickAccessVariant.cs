using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Entities
{
    public class UserQuickAccessVariant
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int VariantId { get; set; }
        public virtual User User { get; set; }
        public virtual ProductVariant Variant { get; set; }
    }
}
