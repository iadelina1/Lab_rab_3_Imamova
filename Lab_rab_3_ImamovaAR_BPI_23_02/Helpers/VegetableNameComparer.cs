using Lab_rab_3_ImamovaAR_BPI_23_02.Models;

namespace Lab_rab_3_ImamovaAR_BPI_23_02.Helpers
{
    public class VegetableNameComparer : IComparer<Vegetable>
    {
        public int Compare(Vegetable x, Vegetable y)
        {
            if (x == null || y == null) return 0;
            return string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
        }
    }
}