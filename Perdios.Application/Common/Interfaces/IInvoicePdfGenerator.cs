using Perdios.Domain.Entities;

namespace Perdios.Application.Common.Interfaces;

/// <summary>
/// Renders an invoice (with its Client and LineItems already loaded) to a
/// PDF byte stream.
/// </summary>
public interface IInvoicePdfGenerator
{
    byte[] Generate(Invoice invoice);
}
