using System;
using System.Globalization;
using System.Text;

namespace MatrixLab
{
    public class Matrix
    {
        private double[,] data;

        public int Rows { get; private set; }
        public int Columns { get; private set; }

        public double this[int row, int column]
        {
            get { return data[row, column]; }
            set { data[row, column] = value; }
        }

        public Matrix() : this(1, 1) { }

        public Matrix(int rows, int columns)
        {
            if (rows <= 0 || columns <= 0)
                throw new ArgumentException("Розміри мають бути додатними");
            Rows = rows;
            Columns = columns;
            data = new double[rows, columns];
        }

        public Matrix(double[,] values)
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));
            if (values.GetLength(0) == 0 || values.GetLength(1) == 0)
                throw new ArgumentException("Масив порожній");
            Rows = values.GetLength(0);
            Columns = values.GetLength(1);
            data = new double[Rows, Columns];
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Columns; j++)
                    data[i, j] = values[i, j];
        }

        public Matrix(double[] values, int rows, int columns) : this(rows, columns)
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));
            if (values.Length != rows * columns)
                throw new ArgumentException("Невірна довжина масиву");
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < columns; j++)
                    data[i, j] = values[i * columns + j];
        }

        public Matrix(Matrix other) : this(CheckNotNull(other).data) { }

        private static Matrix CheckNotNull(Matrix m)
        {
            if (m == null)
                throw new ArgumentNullException(nameof(m));
            return m;
        }
        public Matrix Add(Matrix other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            if (Rows != other.Rows || Columns != other.Columns)
                throw new ArgumentException("Розміри матриць мають збігатися");

            Matrix result = new Matrix(Rows, Columns);
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Columns; j++)
                    result.data[i, j] = data[i, j] + other.data[i, j];
            return result;
        }

        public Matrix Multiply(Matrix other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));
            if (Columns != other.Rows)
                throw new ArgumentException("Стовпці першої != рядки другої");

            Matrix result = new Matrix(Rows, other.Columns);
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < other.Columns; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < Columns; k++)
                        sum += data[i, k] * other.data[k, j];
                    result.data[i, j] = sum;
                }
            return result;
        }

        public Matrix Multiply(double number)
        {
            Matrix result = new Matrix(Rows, Columns);
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Columns; j++)
                    result.data[i, j] = data[i, j] * number;
            return result;
        }

        public Matrix Transpose()
        {
            Matrix result = new Matrix(Columns, Rows);
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Columns; j++)
                    result.data[j, i] = data[i, j];
            return result;
        }

        public override bool Equals(object obj)
        {
            Matrix other = obj as Matrix;
            if (other == null || Rows != other.Rows || Columns != other.Columns)
                return false;
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Columns; j++)
                    if (data[i, j] != other.data[i, j])
                        return false;
            return true;
        }

        public override int GetHashCode()
        {
            return Rows * 397 ^ Columns;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    sb.Append(data[i, j].ToString(CultureInfo.InvariantCulture));
                    if (j < Columns - 1) sb.Append("\t");
                }
                if (i < Rows - 1) sb.AppendLine();
            }
            return sb.ToString();
        }
    }
}
