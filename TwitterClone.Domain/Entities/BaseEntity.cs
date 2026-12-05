using System;
using System.Collections.Generic;
using System.Text;

namespace TwitterClone.Domain.Entities
{
    public class BaseEntity
    {
        public Guid Id { get; private set; } // set is necessary for EF Core to set the Id when retrieving from the database, but private to prevent external modification
        public DateTime CreatedAt { get; private set; } // without set means it cannot even set within the class itself after initialization
        public DateTime? ModifiedAt { get;  private set; } // ? means Nullable data/property
        public Guid CreatedBy { get; private set; } // done by admins probably
        public Guid? ModifiedBy { get; private set; } // private set gives much readability & improve abstraction too maybe

        public BaseEntity (Guid id) // constructor
        {
            Id = id;
            CreatedAt = DateTime.UtcNow;
        }

        // methods

        public void ModifyAt()
        {
            // conditions checking, erron handling
            ModifiedAt = DateTime.UtcNow;
        }

        
    }
}
