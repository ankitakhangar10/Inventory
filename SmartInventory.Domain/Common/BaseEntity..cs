using System;
using System.Collections.Generic;
using System.Text;

namespace SmartInventory.Domain.Common
{
    public abstract class BaseEntity
    {
        public int id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

    }
}
