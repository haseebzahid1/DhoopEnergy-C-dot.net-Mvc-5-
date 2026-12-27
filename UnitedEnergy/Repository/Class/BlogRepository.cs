using System;
using System.Collections.Generic;
using System.Linq;
using UnitedEnergy.Models;
using UnitedEnergy.Repository.Interface;

namespace UnitedEnergy.Repository.Class
{
    /// <summary>The guides are kept in code. Replace this class to read them from a table instead.</summary>
    public class BlogRepository : IBlogRepository
    {
        private static readonly BlogPost[] Posts =
        {
            new BlogPost
            {
                Slug = "what-size-solar-system",
                Title = "What size solar system do you need?",
                Summary = "Start with the units on your bill, then check your sanctioned load, your roof and the time of day you use power.",
                Topic = "Solar",
                Image = "art-panels.svg",
                ImageAlt = "Rows of solar panels in bright sun",
                ReadMinutes = 3
            },
            new BlogPost
            {
                Slug = "is-a-home-battery-worth-it",
                Title = "Is a home battery worth it?",
                Summary = "It depends on your loadshedding and your night use. Four questions tell you if it is right for you.",
                Topic = "Batteries",
                Image = "art-battery.svg",
                ImageAlt = "A home battery running a lamp and a screen at night",
                ReadMinutes = 3
            },
            new BlogPost
            {
                Slug = "getting-your-home-ready-for-an-ev",
                Title = "Getting your home ready for an EV charger",
                Summary = "Power supply, parking and cable runs decide what you can install. Here is what to check first.",
                Topic = "EV charging",
                Image = "art-ev.svg",
                ImageAlt = "An electric car charging in a car porch with panels on the roof",
                ReadMinutes = 3
            },
            new BlogPost
            {
                Slug = "getting-ready-for-installation-day",
                Title = "Getting ready for installation day",
                Summary = "A few small jobs before we arrive make the day quicker. Here is what to do, and what to keep afterwards.",
                Topic = "Installation",
                Image = "art-install.svg",
                ImageAlt = "A solar panel being lifted onto a roof frame, with a ladder and a hard hat",
                ReadMinutes = 2
            }
        };

        public IReadOnlyList<BlogPost> GetAll()
        {
            return Posts;
        }

        public BlogPost GetBySlug(string slug)
        {
            return Posts.FirstOrDefault(p => string.Equals(p.Slug, slug, StringComparison.OrdinalIgnoreCase));
        }
    }
}
