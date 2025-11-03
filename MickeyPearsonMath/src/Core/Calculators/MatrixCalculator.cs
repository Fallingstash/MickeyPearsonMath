using MickeyPearsonMath.src.Core.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MickeyPearsonMath.src.Core.Calculators {
  public class MatrixCalculator {
    public CalculationResult<double[,]> AddMatrices(double[,] matrix1, double[,] matrix2) {
      if (matrix1.GetLength(0) != matrix2.GetLength(0) || matrix1.GetLength(1) != matrix2.GetLength(1)) {
        return CalculationResult<double[,]>.Failure("Матрицы должны быть одного размера!");
      }

      double[,] result = new double[matrix1.GetLength(0), matrix2.GetLength(1)];

      for (int row = 0; row < matrix1.GetLength(0); ++row) {
        for (int col = 0; col < matrix2.GetLength(1); ++col) {
          result[row, col] = matrix1[row, col] + matrix2[row, col];
        }
      }

      return CalculationResult<double[,]>.Success(result);
    }

    public CalculationResult<double[,]> SubstractionMatrices(double[,] matrix1, double[,] matrix2) {
      if (matrix1.GetLength(0) != matrix2.GetLength(0) || matrix1.GetLength(1) != matrix2.GetLength(1)) {
        return CalculationResult<double[,]>.Failure("Матрицы должны быть одного размера!");
      }

      double[,] result = new double[matrix1.GetLength(0), matrix2.GetLength(1)];

      for (int row = 0; row < matrix1.GetLength(0); ++row) {
        for (int col = 0; col < matrix2.GetLength(1); ++col) {
          result[row, col] = matrix1[row, col] - matrix2[row, col];
        }
      }

      return CalculationResult<double[,]>.Success(result);
    }

    public CalculationResult<double[,]> MultiplyByScalar(double[,] matrix, double scalar) {
      double[,] result = new double[matrix.GetLength(0), matrix.GetLength(1)];

      for (int row = 0; row < matrix.GetLength(0); ++row) {
        for (int col = 0; col < matrix.GetLength(1); ++col) {
          result[row, col] = matrix[row, col] * scalar;
        }
      }

      return CalculationResult<double[,]>.Success(result);
    }

    public CalculationResult<double[,]> MultiplyMatrices(double[,] matrix1, double[,] matrix2) {
      if (matrix1.GetLength(1) != matrix2.GetLength(0)) {
        return CalculationResult<double[,]>.Failure("Количество столбцов первой матрицы должно быть равно количеству строк второй!");
      }

      int rows = matrix1.GetLength(0); 
      int cols = matrix2.GetLength(1);   
      int common = matrix1.GetLength(1); 

      double[,] result = new double[rows, cols];

      for (int row = 0; row < rows; ++row) {
        for (int col = 0; col < cols; ++col) {
          for (int countOfRepeats = 0; countOfRepeats < common; ++countOfRepeats) {
            result[row, col] += matrix1[row, countOfRepeats] * matrix2[countOfRepeats, col];
          }
        }
      }
      return CalculationResult<double[,]>.Success(result);
    }

    public void PrintMatrix(CalculationResult<double[,]> result) {
      if (result.Value == null) {
        Console.WriteLine(result.ErrorMessage);
        return;
      }

      double[,] matrix = result.Value;

      for (int row = 0; row < matrix.GetLength(0); ++row) {
        for (int col = 0; col < matrix.GetLength(1); ++col) {
          Console.Write(matrix[row, col] + " ");
        }
        Console.WriteLine();
      }
    }

    public CalculationResult<double> Determinant(double[,] matrix) {
      if (matrix.GetLength(0) != matrix.GetLength(1))
        return CalculationResult<double>.Failure("Матрица должна быть квадратной!");

      if (matrix.GetLength(0) == 2) {
        double det = matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0];
        return CalculationResult<double>.Success(det);
      }

      return CalculationResult<double>.Failure("Пока только для 2x2");
    }

    public CalculationResult<double[,]> InverseMatrix(double[,] matrix) {
      if (matrix.GetLength(0) != 2 || matrix.GetLength(1) != 2)
        return CalculationResult<double[,]>.Failure("Пока только для матриц 2x2");

      var detResult = Determinant(matrix);
      if (!detResult.IsSuccess || detResult.Value == 0)
        return CalculationResult<double[,]>.Failure("Матрица вырождена (определитель = 0)");

      double det = detResult.Value;
      double[,] inverse = new double[2, 2] {
        { matrix[1,1] / det, -matrix[0,1] / det },
        { -matrix[1,0] / det, matrix[0,0] / det }
    };

      return CalculationResult<double[,]>.Success(inverse);
    }
  }
}
