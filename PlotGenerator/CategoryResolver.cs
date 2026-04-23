using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PlotGenerator.Model;

namespace PlotGenerator
{
    internal class CategoryResolver
    {
        ReadOnlyCollection<string> _categories;

        public CategoryResolver(string[] categories)
        {
            this._categories = categories.AsReadOnly();
        }

        public IEnumerable<CategoryPresentation> Resolve(IEnumerable<string> categories)
        {
            foreach (var category in categories)
            {
                var subCats = category.Split('+', StringSplitOptions.TrimEntries);
                var unknown = subCats.FirstOrDefault(x => !categories.Contains(x));
                if (unknown != null)
                    throw new ArgumentException("Unknown category: " + unknown);

                yield return new CategoryPresentation { CategoryName = category, SubCategories = subCats };
            }
        }

        public IEnumerable<CategoryPresentation> Resolve (bool forAll)
        {
            string[] subCats = new string[_categories.Count];
            _categories.CopyTo(subCats, 0);
            return new[] { new CategoryPresentation { CategoryName = "All", SubCategories = subCats } };
        }
    }
}
