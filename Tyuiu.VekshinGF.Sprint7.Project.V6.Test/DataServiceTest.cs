using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.VekshinGF.Sprint7.Project.V6.Lib;

namespace Tyuiu.VekshinGF.Sprint7.Project.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculateStatistics()
        {
            DataService ds = new DataService();

            string[,] testData = new string[,]
            {
                { "1", "Иванов И.И.", "12.05.1990", "Петрова А.С.", "Терапевт", "Терапия", "ОРВИ", "Да", "6", "Нет", "-" },
                { "2", "Сидоров П.П.", "03.11.1982", "Волков Д.А.", "Кардиолог", "Кардиология", "Гипертония", "Да", "14", "Да", "Курс" }
            };

            Assert.AreEqual(2, ds.GetCount(testData));
            Assert.AreEqual(20, ds.GetSumDays(testData));
            Assert.AreEqual(10.0, ds.GetAvgDays(testData));
            Assert.AreEqual(6, ds.GetMinDays(testData));
            Assert.AreEqual(14, ds.GetMaxDays(testData));
        }
    }
}
