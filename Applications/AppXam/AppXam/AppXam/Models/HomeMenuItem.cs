using System;
using System.Collections.Generic;
using System.Text;

namespace AppXam.Models
{
    public enum MenuItemType
    {
        Browse,
        Users,
        About
    }
    public class HomeMenuItem
    {
        public MenuItemType Id { get; set; }

        public string Title { get; set; }
    }
}
