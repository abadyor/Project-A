using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AnasSert.Accounting.Application.DTOs;
using AnasSert.Accounting.Domain.Entities;

namespace AnasSert.Accounting.Application.Interfaces
{
    public interface IEntryDetailService : IGenericService<EntryDetail, EntryDetailDto, CreateEntryDetailDto, UpdateEntryDetailDto>
    {
        Task<IEnumerable<EntryDetailDto>> GetByJournalIdAsync(int journalId);
        Task<IEnumerable<EntryDetailDto>> GetByAccountIdAsync(int accountId, DateTime? startDate = null, DateTime? endDate = null);
        Task<decimal> GetAccountBalanceAsync(int accountId, DateTime asOfDate);
        Task<IEnumerable<EntryDetailDto>> CreateBatchAsync(IEnumerable<CreateEntryDetailDto> entries);
        Task UpdateBatchAsync(IEnumerable<UpdateEntryDetailDto> entries);
        Task<bool> ValidateEntryDetailsAsync(int journalId);
        Task<bool> CheckDebitCreditBalanceAsync(int journalId);
    }
}