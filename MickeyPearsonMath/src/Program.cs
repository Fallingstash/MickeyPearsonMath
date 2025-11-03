using MickeyPearsonMath.src.Core.Calculators;
using MickeyPearsonMath.src.Core.Exceptions;
using System;

namespace MickeyPearsonMath {
  class Program {
    static void Main(string[] args) {
      Console.WriteLine("* MICKEY PEARSON MATH FRAMEWORK *");
      Console.WriteLine("Система запущена. Готов к работе, босс.");

      TestBasicOperations();
    }

    static void TestBasicOperations() {
      Console.WriteLine("\n=== ТЕСТИРОВАНИЕ ОПЕРАЦИЙ ===");
      var calculator = new AdvancedCalculator();

      Console.WriteLine("\n=== ТЕСТИРОВАНИЕ ДЕЛЕНИЯ ===");

      // Тест 1: Нормальное деление
      var result1 = calculator.Divide(10, 2);
      Console.WriteLine($"10 / 2 = {result1.Value} (Успех: {result1.IsSuccess})");

      // Тест 2: Деление на ноль
      var result2 = calculator.Divide(10, 0);
      Console.WriteLine($"10 / 0 = ОШИБКА: {result2.ErrorMessage}");

      // Тест 3: Некорректные числа
      var result3 = calculator.Divide(double.NaN, 5);
      Console.WriteLine($"NaN / 5 = ОШИБКА: {result3.ErrorMessage}");

      // Тест 4: Бесконечность
      var result4 = calculator.Divide(6, double.PositiveInfinity);
      Console.WriteLine($"6 / Infinity = ОШИБКА: {result4.ErrorMessage}");

      Console.WriteLine("\n=== ТЕСТИРОВАНИЕ КВАДРАТНОГО УРАВНЕНИЯ ===");


      var result5 = calculator.SolveQuadratic(1, -5, 6);

      if (result5.IsSuccess) {
        if (result5.Value.Length == 1) {
          Console.WriteLine($"Корень {result5.Value[0]}");
        }
        Console.WriteLine($"Корни: {result5.Value[0]} и {result5.Value[1]}");
      }

      Console.WriteLine("\n=== ТЕСТИРОВАНИЕ  ВОЗВЕДЕНИЯ В СТЕПЕНЬ ===");

      var result6 = calculator.Power(2, 3); // 8
      var result7 = calculator.Power(-2, 2); // 4  
      var result8 = calculator.Power(0, 0); // Неопределённость

      Console.WriteLine($"2^3 = {result6.Value}");
      Console.WriteLine($"(-2)^2 = {result7.Value}");
      Console.WriteLine($"0^0 = {result8.ErrorMessage}");

      Console.WriteLine("\n=== ТЕСТИРОВАНИЕ  МАТРИЦ ===");

      var calculatorM = new MatrixCalculator();

      double[,] matrix1 = new double[,] {
        {1, 2, 3 },
        {2, 4, 6 }
      };

      double scalar = 5;


      double[,] matrix2 = new double[,] {
        {1, 2},
        {2, 4},
        {4, 5}
      };


      var result9 = calculatorM.AddMatrices(matrix1, matrix1);
      var result10 = calculatorM.SubstractionMatrices(matrix1, matrix1);
      var result11 = calculatorM.MultiplyByScalar(matrix1, scalar);
      var result12 = calculatorM.MultiplyMatrices(matrix1, matrix2);

      Console.WriteLine("Сложение матриц:");
      calculatorM.PrintMatrix(result9);


      Console.WriteLine("Вычитание матриц:");
      calculatorM.PrintMatrix(result10);

      Console.WriteLine("Умножение матрицы на скаляр:");
      calculatorM.PrintMatrix(result11);

      Console.WriteLine("Умножение матриц:");
      calculatorM.PrintMatrix(result12);
    }

    static void ProcessUserInput(string inputA, string inputB) {
      var calculator = new AdvancedCalculator();

      try {
        double a = double.Parse(inputA);
        double b = double.Parse(inputB);

        //Пока что заглушка.

        var result = calculator.Power(a, b);

        if (!result.IsSuccess) {
          throw new MathDomainException(result.ErrorMessage);
        }

        Console.WriteLine($"Результат: {result.Value}");
      }
      catch (FormatException) {
        throw new MathDomainException("Некорректный числовой формат");
      }
    }

  }
}