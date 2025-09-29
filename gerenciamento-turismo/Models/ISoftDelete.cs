using System;

namespace gerenciamento_turismo.Models
{
    public interface ISoftDelete
    {
        DateTime? DeletedAt { get; set; }
    }
}