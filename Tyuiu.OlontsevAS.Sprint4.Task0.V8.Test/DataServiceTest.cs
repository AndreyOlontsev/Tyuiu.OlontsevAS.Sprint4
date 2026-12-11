using Tyuiu.OlontsevAS.Sprint4.Task0.V8.Lib;

namespace Tyuiu.OlontsevAS.Sprint4.Task0.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMultEvenArrEl()
        {
            DataService ds = new DataService();
            int[] array = { 1, 6, 3, 7, 5, 4, 2, 7, 8, 9 };
            int res = ds.GetMultEvenArrEl(array);
            int wait = 384;
            Assert.AreEqual(wait, res);
        }
    }
}
