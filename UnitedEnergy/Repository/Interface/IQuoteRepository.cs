using UnitedEnergy.Entities;

namespace UnitedEnergy.Repository.Interface
{
    public interface IQuoteRepository
    {
        /// <summary>Saves the quote request and returns its number, for example QT00001.</summary>
        string AddQuote(QuoteRequest quote);
    }
}
