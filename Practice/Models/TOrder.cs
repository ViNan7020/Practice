using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Practice.Models;

public partial class TOrder : IValidatableObject
{
    public int FOrderId { get; set; }

    public int FUserId { get; set; }

    public DateTime FOrderDate { get; set; }

    [Required(ErrorMessage = "Пользователь не указан")]
    public virtual TUser FUser { get; set; } = null!;

    public virtual ICollection<TOrderCompound> TOrderCompounds { get; set; } = new List<TOrderCompound>();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FOrderDate == default)
            yield return new ValidationResult("Дата заказа не указана", new[] { nameof(FOrderDate) });
        else if (FOrderDate.Date > DateTime.Today)
            yield return new ValidationResult("Дата заказа не может быть в будущем", new[] { nameof(FOrderDate) });
    }
}
