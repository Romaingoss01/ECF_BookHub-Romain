using BookHub.LoanService.Domain.Entities;
using BookHub.LoanService.Domain.Ports;

namespace BookHub.LoanService.Infrastructure.Persistence;

public class FakeLoanRepository : ILoanRepository
{
    private readonly List<Loan> _loans = new();
    private readonly object _lock = new();

    public Task<IEnumerable<Loan>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult(_loans.AsEnumerable());
        }
    }

    public Task<Loan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var loan = _loans.FirstOrDefault(l => l.Id == id);
            return Task.FromResult(loan);
        }
    }

    public Task<IEnumerable<Loan>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var loans = _loans.Where(l => l.UserId == userId).ToList();
            return Task.FromResult(loans.AsEnumerable());
        }
    }

    public Task<IEnumerable<Loan>> GetActiveByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var loans = _loans.Where(l => l.UserId == userId && l.Status == LoanStatus.Active).ToList();
            return Task.FromResult(loans.AsEnumerable());
        }
    }

    public Task<IEnumerable<Loan>> GetOverdueLoansAsync(CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var loans = _loans.Where(l => l.IsOverdue).ToList();
            return Task.FromResult(loans.AsEnumerable());
        }
    }

    public Task<Loan?> GetActiveByBookIdAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var loan = _loans.FirstOrDefault(l => l.BookId == bookId && l.Status == LoanStatus.Active);
            return Task.FromResult(loan);
        }
    }

    public Task<int> GetActiveLoansCountByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var count = _loans.Count(l => l.UserId == userId && l.Status == LoanStatus.Active);
            return Task.FromResult(count);
        }
    }

    public Task<Loan> AddAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            _loans.Add(loan);
            return Task.FromResult(loan);
        }
    }

    public Task<Loan> UpdateAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var index = _loans.FindIndex(l => l.Id == loan.Id);
            if (index >= 0)
                _loans[index] = loan;
            return Task.FromResult(loan);
        }
    }
}
