using System;
using UnitedEnergy.Entities;
using UnitedEnergy.Repository.Interface;

namespace UnitedEnergy.Repository.Class
{
    public class ContactRepository : IContactRepository
    {
        /// <summary>"Unread", the same number as in dbo.ContactUsStatus.</summary>
        private const int UnreadStatusId = 0;

        private readonly AcuteEntities _context;

        public ContactRepository(AcuteEntities context)
        {
            _context = context;
        }

        public string AddContact(Contact contact)
        {
            if (contact == null)
            {
                throw new ArgumentNullException(nameof(contact));
            }

            contact.StatusId = UnreadStatusId;
            contact.CreatedOn = DateTime.Now;
            contact.Active = true;

            _context.Contacts.Add(contact);
            _context.SaveChanges();

            // SQL Server works out RequestNo, and SaveChanges reads it back.
            return contact.RequestNo;
        }
    }
}
