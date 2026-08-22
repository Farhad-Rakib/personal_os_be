using System.Text.RegularExpressions;
using Perdios.Application.Common.Exceptions;
using Perdios.Application.Common.Interfaces;
using Perdios.Application.Invoices.Dtos;
using Perdios.Domain.Entities;
using Perdios.Domain.Enums;

namespace Perdios.Application.Invoices;

public sealed partial class InvoiceService : IInvoiceService
{
    private const string FreelanceIncomeCategoryName = "Freelance Income";

    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IInvoiceLineItemRepository _invoiceLineItemRepository;
    private readonly IClientRepository _clientRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IFinanceCategoryRepository _financeCategoryRepository;
    private readonly IFinanceTransactionRepository _financeTransactionRepository;
    private readonly IInvoicePdfGenerator _pdfGenerator;
    private readonly IUnitOfWork _unitOfWork;

    public InvoiceService(
        IInvoiceRepository invoiceRepository,
        IInvoiceLineItemRepository invoiceLineItemRepository,
        IClientRepository clientRepository,
        IProjectRepository projectRepository,
        IFinanceCategoryRepository financeCategoryRepository,
        IFinanceTransactionRepository financeTransactionRepository,
        IInvoicePdfGenerator pdfGenerator,
        IUnitOfWork unitOfWork)
    {
        _invoiceRepository = invoiceRepository;
        _invoiceLineItemRepository = invoiceLineItemRepository;
        _clientRepository = clientRepository;
        _projectRepository = projectRepository;
        _financeCategoryRepository = financeCategoryRepository;
        _financeTransactionRepository = financeTransactionRepository;
        _pdfGenerator = pdfGenerator;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<InvoiceDto>> GetAllAsync(long userId, CancellationToken cancellationToken = default)
    {
        var invoices = await _invoiceRepository.GetAllByUserIdAsync(userId, cancellationToken);
        return invoices.Select(i => ToDto(i)).ToList();
    }

    public async Task<InvoiceDto> GetByIdAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var invoice = await GetOwnedAsync(userId, id, cancellationToken);
        return ToDto(invoice);
    }

    public async Task<InvoiceDto> CreateAsync(long userId, CreateInvoiceRequestDto request, CancellationToken cancellationToken = default)
    {
        var client = await _clientRepository.GetByIdForUserAsync(request.ClientId, userId, cancellationToken)
            ?? throw new ClientNotFoundException();

        if (request.ProjectId.HasValue)
        {
            var project = await _projectRepository.GetByIdForUserAsync(request.ProjectId.Value, userId, cancellationToken);
            if (project is null)
                throw new ProjectNotFoundException();
        }

        var invoiceNumber = string.IsNullOrWhiteSpace(request.InvoiceNumber)
            ? await GenerateInvoiceNumberAsync(userId, cancellationToken)
            : request.InvoiceNumber.Trim();

        if (await _invoiceRepository.IsInvoiceNumberTakenAsync(userId, invoiceNumber, null, cancellationToken))
            throw new DuplicateInvoiceNumberException(invoiceNumber);

        var lineItems = BuildLineItems(request.LineItems);
        var subtotal = lineItems.Sum(li => li.LineTotal);

        var invoice = new Invoice
        {
            UserId = userId,
            ClientId = request.ClientId,
            ProjectId = request.ProjectId,
            InvoiceNumber = invoiceNumber,
            IssueDate = request.IssueDate,
            DueDate = request.DueDate,
            Status = request.Status,
            Subtotal = subtotal,
            Total = subtotal,
            LineItems = lineItems
        };

        await _invoiceRepository.AddAsync(invoice, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(invoice, client);
    }

    public async Task<InvoiceDto> UpdateAsync(long userId, long id, UpdateInvoiceRequestDto request, CancellationToken cancellationToken = default)
    {
        var invoice = await GetOwnedAsync(userId, id, cancellationToken);
        var client = await _clientRepository.GetByIdForUserAsync(request.ClientId, userId, cancellationToken)
            ?? throw new ClientNotFoundException();

        if (request.ProjectId.HasValue)
        {
            var project = await _projectRepository.GetByIdForUserAsync(request.ProjectId.Value, userId, cancellationToken);
            if (project is null)
                throw new ProjectNotFoundException();
        }

        if (await _invoiceRepository.IsInvoiceNumberTakenAsync(userId, request.InvoiceNumber, id, cancellationToken))
            throw new DuplicateInvoiceNumberException(request.InvoiceNumber);

        _invoiceLineItemRepository.DeleteRange(invoice.LineItems);
        var lineItems = BuildLineItems(request.LineItems);
        var subtotal = lineItems.Sum(li => li.LineTotal);

        invoice.ClientId = request.ClientId;
        invoice.ProjectId = request.ProjectId;
        invoice.InvoiceNumber = request.InvoiceNumber;
        invoice.IssueDate = request.IssueDate;
        invoice.DueDate = request.DueDate;
        invoice.Status = request.Status;
        invoice.Subtotal = subtotal;
        invoice.Total = subtotal;
        invoice.LineItems = lineItems;

        _invoiceRepository.Update(invoice);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(invoice, client);
    }

    public async Task DeleteAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var invoice = await GetOwnedAsync(userId, id, cancellationToken);

        _invoiceRepository.Delete(invoice);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<InvoiceDto> MarkPaidAsync(long userId, long id, MarkPaidRequestDto request, CancellationToken cancellationToken = default)
    {
        var invoice = await GetOwnedAsync(userId, id, cancellationToken);
        invoice.Status = InvoiceStatus.Paid;

        if (request.LinkToFinanceTransaction && invoice.LinkedFinanceTransactionId is null)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var categoryId = await GetOrCreateFreelanceIncomeCategoryIdAsync(userId, cancellationToken);

                var transaction = new FinanceTransaction
                {
                    UserId = userId,
                    Date = DateTime.UtcNow,
                    Amount = invoice.Total,
                    Type = TransactionType.Income,
                    FinanceCategoryId = categoryId,
                    Description = $"Invoice {invoice.InvoiceNumber}"
                };
                await _financeTransactionRepository.AddAsync(transaction, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                invoice.LinkedFinanceTransactionId = transaction.Id;
                _invoiceRepository.Update(invoice);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }
        else
        {
            _invoiceRepository.Update(invoice);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return ToDto(invoice);
    }

    public async Task<byte[]> GeneratePdfAsync(long userId, long id, CancellationToken cancellationToken = default)
    {
        var invoice = await GetOwnedAsync(userId, id, cancellationToken);
        return _pdfGenerator.Generate(invoice);
    }

    private async Task<long> GetOrCreateFreelanceIncomeCategoryIdAsync(long userId, CancellationToken cancellationToken)
    {
        var categories = await _financeCategoryRepository.GetAllByUserIdAsync(userId, cancellationToken);
        var existing = categories.FirstOrDefault(c => c.Name == FreelanceIncomeCategoryName && c.Type == TransactionType.Income);
        if (existing is not null)
            return existing.Id;

        var category = new FinanceCategory { UserId = userId, Name = FreelanceIncomeCategoryName, Type = TransactionType.Income };
        await _financeCategoryRepository.AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return category.Id;
    }

    private async Task<string> GenerateInvoiceNumberAsync(long userId, CancellationToken cancellationToken)
    {
        var invoices = await _invoiceRepository.GetAllByUserIdAsync(userId, cancellationToken);
        var maxSuffix = 0;

        foreach (var invoice in invoices)
        {
            var match = InvoiceNumberRegex().Match(invoice.InvoiceNumber);
            if (match.Success && int.TryParse(match.Groups[1].Value, out var suffix))
            {
                maxSuffix = Math.Max(maxSuffix, suffix);
            }
        }

        return $"INV-{(maxSuffix + 1):D4}";
    }

    private static List<InvoiceLineItem> BuildLineItems(IReadOnlyList<CreateInvoiceLineItemRequestDto> requests) =>
        requests.Select(li => new InvoiceLineItem
        {
            Description = li.Description,
            Quantity = li.Quantity,
            UnitPrice = li.UnitPrice,
            LineTotal = li.Quantity * li.UnitPrice
        }).ToList();

    private async Task<Invoice> GetOwnedAsync(long userId, long id, CancellationToken cancellationToken)
    {
        return await _invoiceRepository.GetByIdForUserAsync(id, userId, cancellationToken)
            ?? throw new InvoiceNotFoundException();
    }

    private static InvoiceDto ToDto(Invoice invoice, Client? client = null) => new(
        invoice.Id,
        invoice.ClientId,
        (client ?? invoice.Client)?.Name ?? string.Empty,
        invoice.ProjectId,
        invoice.InvoiceNumber,
        invoice.IssueDate,
        invoice.DueDate,
        invoice.Status,
        invoice.Subtotal,
        invoice.Total,
        invoice.LinkedFinanceTransactionId,
        invoice.DueDate.Date < DateTime.UtcNow.Date && invoice.Status != InvoiceStatus.Paid,
        invoice.LineItems.Select(li => new InvoiceLineItemDto(li.Id, li.Description, li.Quantity, li.UnitPrice, li.LineTotal)).ToList());

    [GeneratedRegex(@"^INV-(\d+)$")]
    private static partial Regex InvoiceNumberRegex();
}
