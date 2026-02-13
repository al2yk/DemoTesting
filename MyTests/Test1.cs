using WSUniversalLib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace MyTests
{
    [TestClass]
    public sealed class Test1
    {
        Calculation class1 = new Calculation();

        [TestMethod]
        public void TestMethodAreEqual_true()
        {
            // метод, проверяющий, что фактический результат равен ожидаемому
            int except = 114146;
            int actual = class1.GetQuantityForProduct(3, 1, 15, 20, 45);
            Assert.AreEqual(except, actual);
        }

        [TestMethod]
        public void TestMethodAreNotEqual_true()
        {
            // метод, проверяющий, что фактический результат не равен ожидаемому
            int except = 114;
            int actual = class1.GetQuantityForProduct(3, 1, 15, 20, 45);
            Assert.AreNotEqual(except, actual);
        }
        [TestMethod]
        public void TestMethodTrue_true()
        {
            int except = 114146;
            int actual = class1.GetQuantityForProduct(3, 1, 15, 20, 45);
            Assert.IsTrue(except == actual);
        }
        [TestMethod]
        public void TestMethodFalse_false()
        {
            int except = 114;
            int actual = class1.GetQuantityForProduct(3, 1, 15, 20, 45);
            Assert.IsFalse(except == actual);
        }
        [TestMethod]
        public void TestMethodIsType_TrueInt()
        {
            // метод, проверяющий, что мы ожидаем int
            int actual = class1.GetQuantityForProduct(3, 1, 15, 20, 45);
            Assert.IsInstanceOfType(actual, typeof(int));
        }
        [TestMethod]
        public void TestMethodIsType_FalseDouble()
        {
            // метод, проверяющий, что не ожидаем double
            int actual = class1.GetQuantityForProduct(3, 1, 15, 20, 45);
            Assert.IsNotInstanceOfType(actual, typeof(double));
        }

        [TestMethod]
        public void TestMethodProductTypeIsNotExist()
        {
            int except = -1;
            int actual = class1.GetQuantityForProduct(4, 1, 15, 20, 45);
            Assert.AreEqual(except, actual);
        }
        [TestMethod]
        public void TestMethodMaterialTypeIsNotExist()
        {
            int except = -1;
            int actual = class1.GetQuantityForProduct(3, 5, 15, 20, 45);
            Assert.AreEqual(except, actual);
        }
        [TestMethod]
        public void TestMethodCountIsLessThenZero()
        {
            // Количество не может быть меньше ноль
            int except = -2;
            int actual = class1.GetQuantityForProduct(3, 5, -9234, 20, 45);
            Assert.AreEqual(except, actual);
        }
        [TestMethod]
        public void TestMethodWidthIsLessThenZero()
        {
            // Ширина не может быть меньше ноль
            int except = -3;
            int actual = class1.GetQuantityForProduct(3, 5, 15, 0, 45);
            Assert.AreEqual(except, actual);
        }
        [TestMethod]
        public void TestMethodLengthIsLessThenZero()
        {
            // Длина не может быть меньше ноль
            int except = -4;
            int actual = class1.GetQuantityForProduct(3, 5, 15, 20, -45);
            Assert.AreEqual(except, actual);
        }

        [TestMethod]
        public void TestMethodIsNotNull_true()
        {
            //метод, проверяющий, что возвращаемое значение не пустое
            int except = class1.GetQuantityForProduct(3, 5, 15, 20, -45);
            Assert.IsNotNull(except);
        }
    }
}
