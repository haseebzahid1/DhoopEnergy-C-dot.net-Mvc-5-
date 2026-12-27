using UnitedEnergy.Entities;

namespace UnitedEnergy.Repository.Interface
{
    public interface IContactRepository
    {
        /// <summary>Saves the contact message and returns its number, for example CN00001.</summary>
        string AddContact(Contact contact);
    }
}
