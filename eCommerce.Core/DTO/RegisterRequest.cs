using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using eCommerce.Core.DTO;

public record RegisterRequest(
  string? Email,
  string? Password,
  string? PersonName,
  GenderOptions Gender);