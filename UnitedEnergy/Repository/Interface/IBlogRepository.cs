using System.Collections.Generic;
using UnitedEnergy.Models;

namespace UnitedEnergy.Repository.Interface
{
    public interface IBlogRepository
    {
        IReadOnlyList<BlogPost> GetAll();

        /// <summary>Returns null when there is no guide with this slug.</summary>
        BlogPost GetBySlug(string slug);
    }
}
