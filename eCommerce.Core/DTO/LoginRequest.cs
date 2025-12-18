using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eCommerce.Core.DTO;

/// <summary>
/// DTO (Data Transfer Object) for login requests.
/// Uses record type for immutability and value-based equality.
/// </summary>
public record LoginRequest(
  string? Email,
  string? Password);
