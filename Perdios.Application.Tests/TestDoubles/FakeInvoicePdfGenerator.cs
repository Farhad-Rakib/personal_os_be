using Perdios.Application.Common.Interfaces;
using Perdios.Domain.Entities;

namespace Perdios.Application.Tests.TestDoubles;

public sealed class FakeInvoicePdfGenerator : IInvoicePdfGenerator
{
    public Invoice? LastInvoice { get; private set; }

    public byte[] Generate(Invoice invoice)
    {
        LastInvoice = invoice;
        return new byte[] { 1, 2, 3 };
    }
}
