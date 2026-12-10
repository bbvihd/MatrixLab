using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MatrixLab;

namespace MatrixLab.Tests
{
    [TestClass]
    public class UnitTest
    {
        // Тест 1: додавання двох матриць однакового розміру дає матрицю суми
        [TestMethod]
        public void Add_SameSizeMatrices_ReturnsSum()
        {
            // Arrange
            Matrix a = new Matrix(new double[,] { { 1, 2 }, { 3, 4 } });
            Matrix b = new Matrix(new double[,] { { 5, 6 }, { 7, 8 } });
            Matrix expected = new Matrix(new double[,] { { 6, 8 }, { 10, 12 } });
            // Act
            Matrix actual = a.Add(b);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        // Тест 2 додавання нульової матриці не змінює вихідну матрицю
        [TestMethod]
        public void Add_ZeroMatrix_ReturnsSameMatrix()
        {
            // Arrange
            Matrix a = new Matrix(new double[,] { { 1, 2 }, { 3, 4 } });
            Matrix zero = new Matrix(2, 2);
            // Act
            Matrix actual = a.Add(zero);
            // Assert
            Assert.AreEqual(a, actual);
        }

        // Тест 3: додавання матриць різних розмірів викликає ArgumentException
        [TestMethod]
        public void Add_DifferentSizes_ThrowsArgumentException()
        {
            // Arrange
            Matrix a = new Matrix(2, 2);
            Matrix b = new Matrix(2, 3);
            // Act
            Action action = () => a.Add(b);
            // Assert
            Assert.ThrowsException<ArgumentException>(action);
        }

        // Тест 4: додавання з null викликає ArgumentNullException
        [TestMethod]
        public void Add_NullArgument_ThrowsArgumentNullException()
        {
            // Arrange
            Matrix a = new Matrix(2, 2);
            // Act
            Action action = () => a.Add(null);
            // Assert
            Assert.ThrowsException<ArgumentNullException>(action);
        }

        // Тест 5: добуток матриць 2x3 і 3x2 дає матрицю 2x2
        [TestMethod]
        public void Multiply_CompatibleSizes_ReturnsProduct()
        {
            // Arrange
            Matrix a = new Matrix(new double[,] { { 1, 2, 3 }, { 4, 5, 6 } });
            Matrix b = new Matrix(new double[,] { { 7, 8 }, { 9, 10 }, { 11, 12 } });
            Matrix expected = new Matrix(new double[,] { { 58, 64 }, { 139, 154 } });
            // Act
            Matrix actual = a.Multiply(b);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        // Тест 6: множення на одиничну матрицю не змінює вихідну матрицю
        [TestMethod]
        public void Multiply_IdentityMatrix_ReturnsSameMatrix()
        {
            // Arrange
            Matrix a = new Matrix(new double[,] { { 1, 2 }, { 3, 4 } });
            Matrix identity = new Matrix(new double[,] { { 1, 0 }, { 0, 1 } });
            // Act
            Matrix actual = a.Multiply(identity);
            // Assert
            Assert.AreEqual(a, actual);
        }

        // Тест 7: множення матриць з неузгодженими розмірами викликає ArgumentException
        [TestMethod]
        public void Multiply_IncompatibleSizes_ThrowsArgumentException()
        {
            // Arrange
            Matrix a = new Matrix(2, 3);
            Matrix b = new Matrix(2, 3);
            // Act
            Action action = () => a.Multiply(b);
            // Assert
            Assert.ThrowsException<ArgumentException>(action);
        }

        // Тест 8: множення рядка на стовпець дає матрицю 1x1
        [TestMethod]
        public void Multiply_RowByColumn_ReturnsOneByOneMatrix()
        {
            // Arrange
            Matrix row = new Matrix(new double[,] { { 1, 2, 3 } });
            Matrix column = new Matrix(new double[,] { { 4 }, { 5 }, { 6 } });
            Matrix expected = new Matrix(new double[,] { { 32 } });
            // Act
            Matrix actual = row.Multiply(column);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        // Тест 9: множення на матрицю null викликає ArgumentNullException
        [TestMethod]
        public void Multiply_NullMatrix_ThrowsArgumentNullException()
        {
            // Arrange
            Matrix a = new Matrix(2, 2);
            // Act
            Action action = () => a.Multiply((Matrix)null);
            // Assert
            Assert.ThrowsException<ArgumentNullException>(action);
        }

        // Тест 10: множення матриці на додатне число множить усі елементи
        [TestMethod]
        public void MultiplyByNumber_PositiveNumber_ScalesAllElements()
        {
            // Arrange
            Matrix a = new Matrix(new double[,] { { 1, 2 }, { 3, 4 } });
            Matrix expected = new Matrix(new double[,] { { 2, 4 }, { 6, 8 } });
            // Act
            Matrix actual = a.Multiply(2.0);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        // Тест 11: множення на нуль дає нульову матрицю
        [TestMethod]
        public void MultiplyByNumber_Zero_ReturnsZeroMatrix()
        {
            // Arrange
            Matrix a = new Matrix(new double[,] { { 1, 2 }, { 3, 4 } });
            Matrix expected = new Matrix(2, 2);
            // Act
            Matrix actual = a.Multiply(0.0);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        // Тест 12: множення на від'ємне число змінює знаки елементів
        [TestMethod]
        public void MultiplyByNumber_NegativeNumber_ChangesSigns()
        {
            // Arrange
            Matrix a = new Matrix(new double[,] { { 1, 2 }, { 3, 4 } });
            Matrix expected = new Matrix(new double[,] { { -1, -2 }, { -3, -4 } });
            // Act
            Matrix actual = a.Multiply(-1.0);
            // Assert
            Assert.AreEqual(expected, actual);
        }

        // Тест 13: транспонування квадратної матриці міняє місцями рядки і стовпці
        [TestMethod]
        public void Transpose_SquareMatrix_SwapsRowsAndColumns()
        {
            // Arrange
            Matrix a = new Matrix(new double[,] { { 1, 2 }, { 3, 4 } });
            Matrix expected = new Matrix(new double[,] { { 1, 3 }, { 2, 4 } });
            // Act
            Matrix actual = a.Transpose();
            // Assert
            Assert.AreEqual(expected, actual);
        }

        // Тест 14 транспонування матриці 2x3 дає матрицю 3x2
        [TestMethod]
        public void Transpose_RectangularMatrix_ChangesDimensions()
        {
            // Arrange
            Matrix a = new Matrix(new double[,] { { 1, 2, 3 }, { 4, 5, 6 } });
            Matrix expected = new Matrix(new double[,] { { 1, 4 }, { 2, 5 }, { 3, 6 } });
            // Act
            Matrix actual = a.Transpose();
            // Assert
            Assert.AreEqual(expected, actual);
        }

        // Тест 15 транспонування матриці-рядка дає матрицю-стовпець
        [TestMethod]
        public void Transpose_SingleRow_ReturnsSingleColumn()
        {
            // Arrange
            Matrix row = new Matrix(new double[,] { { 1, 2, 3 } });
            Matrix expected = new Matrix(new double[,] { { 1 }, { 2 }, { 3 } });
            // Act
            Matrix actual = row.Transpose();
            // Assert
            Assert.AreEqual(expected, actual);
        }
    }
}