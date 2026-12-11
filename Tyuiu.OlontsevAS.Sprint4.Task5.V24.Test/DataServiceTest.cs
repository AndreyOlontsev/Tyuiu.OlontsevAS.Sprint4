using Tyuiu.OlontsevAS.Sprint4.Task5.V24.Lib;

namespace Tyuiu.OlontsevAS.Sprint4.Task5.V24.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int[,] matrix = new int[5, 5]
            {
                { -7,  1,  0,  3, -2 },
                {  5, -4,  2, -1,  6 },
                {  0, -3,  4,  1, -5 },
                { -6,  2, -2,  5,  0 },
                {  3, -1,  6, -4,  2 }
            };
            int res = ds.Calculate(matrix);
            int wait = 12;
            Assert.AreEqual(wait, res);
        }
    }
}
