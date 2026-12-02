using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Common
{
    public abstract class BaseEntity
    {
        /// <summary>
        /// Unique identifier for this entity.
        /// </summary>
        public virtual Guid Id { get; set; }

        /// <summary>
        /// Initializes a new instance of BaseEntity with a new GUID.
        /// </summary>
        protected BaseEntity()
        {
            Id = Guid.NewGuid();
        }

    }
}
