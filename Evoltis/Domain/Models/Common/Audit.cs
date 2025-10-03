using System;

namespace Domain.Models.Common
{
    public abstract class Audit
    {
        public DateTime Created { get; set; }
        public DateTime? Updated { get; set; }
    }
}
