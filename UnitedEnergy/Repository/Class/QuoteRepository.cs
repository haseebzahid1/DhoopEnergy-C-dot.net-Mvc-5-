using System;
using UnitedEnergy.Entities;
using UnitedEnergy.Repository.Interface;

namespace UnitedEnergy.Repository.Class
{
    public class QuoteRepository : IQuoteRepository
    {
        /// <summary>"Unread", the same number as in dbo.ContactUsStatus.</summary>
        private const int UnreadStatusId = 0;

        private readonly AcuteEntities _context;

        public QuoteRepository(AcuteEntities context)
        {
            _context = context;
        }

        public string AddQuote(QuoteRequest quote)
        {
            if (quote == null)
            {
                throw new ArgumentNullException(nameof(quote));
            }

            quote.StatusId = UnreadStatusId;
            quote.CreatedOn = DateTime.Now;
            quote.Active = true;

            _context.QuoteRequests.Add(quote);
            _context.SaveChanges();

            // SQL Server works out RequestNo, and SaveChanges reads it back.
            return quote.RequestNo;
        }
    }
}
