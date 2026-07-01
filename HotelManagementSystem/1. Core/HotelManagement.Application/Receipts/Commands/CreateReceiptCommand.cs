using System.Threading.Tasks;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Interfaces;

namespace HotelManagement.Application.Receipts.Commands;

public class CreateReceiptCommand
{
    private readonly IReceiptRepository _receiptRepository;

    public CreateReceiptCommand(IReceiptRepository receiptRepository)
    {
        _receiptRepository = receiptRepository;
    }

    public async Task<Receipt> ExecuteAsync(Receipt receipt)
    {
        await _receiptRepository.AddAsync(receipt);
        return receipt;
    }
}
