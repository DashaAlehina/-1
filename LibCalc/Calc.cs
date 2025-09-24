
namespace LibCalc
{
    public static class CalcDifMas
    {
        public static int DiffMas(int[] mas)
        {
            int d = mas[0];
            for (int i = 0; i < mas.Length; i++)
            {
                d -= mas[i];
            }
            return d;
        }
    }

}
