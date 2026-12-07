using System;
using System.Collections.Generic;
using System.Text;

namespace Jarasoft.Sicotyc.Domain.Entities
{
    public class BaseEntity
    {
        public Guid Id { get; protected set; }
        public bool IsActive { get; protected set; }
        public DateTime CreatedAt { get; protected set; }
        public DateTime? UpdatedAt { get; protected set; }

        protected BaseEntity()
        {
            Id = Guid.NewGuid();
            IsActive = true;
        }

        public void RecordCreationTime(DateTime createdAtUtc)
        {
            CreatedAt = createdAtUtc;
        }

        public void RecordUpdateTime(DateTime updatedAtUtc)
        {
            UpdatedAt = updatedAtUtc;
        }

        protected void Delete()
        {
            IsActive = false;
        }
    }
}
