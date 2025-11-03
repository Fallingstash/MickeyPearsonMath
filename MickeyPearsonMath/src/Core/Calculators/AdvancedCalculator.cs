using MickeyPearsonMath.src.Core.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MickeyPearsonMath.src.Core.Calculators {
  public class AdvancedCalculator {
    public CalculationResult<double> Divide(double numerator, double denominator) {

      if (denominator == 0) {
        return CalculationResult<double>.Failure("Деление на 0");
      }

      if (Double.IsNaN(denominator) || Double.IsNaN(numerator)) {
        return CalculationResult<double>.Failure("Одно из чисел не является числом");
      }

      if (double.IsInfinity(numerator) || double.IsInfinity(denominator)) {
        return CalculationResult<double>.Failure("Одно из чисел является бесконечностью");
      }

      return CalculationResult<double>.Success(numerator / denominator);
    }

    public CalculationResult<double[]> SolveQuadratic(double a, double b, double c) {

      if (a == 0) {
        return CalculationResult<double[]>.Failure("Коэффицент при x квадрат равен 0");
      }

      double discriminant = b * b - 4 * a * c;

      if (discriminant < 0) {
        return CalculationResult<double[]>.Failure("Дискриминант меньше 0! Корней нет");
      } else if (discriminant == 0) {
        double result = -1 * b / (2 * a);
        return CalculationResult<double[]>.Success([result]);
      } else {
        double sqrtDiscriminant = Math.Sqrt(discriminant);
        double root1 = (-1 * b - sqrtDiscriminant) / (2 * a);
        double root2 = (-1 * b + sqrtDiscriminant) / (2 * a);
        return CalculationResult<double[]>.Success([root1, root2]);
      }
    }

    public CalculationResult<double> Power(double baseNumber, double exponent) {

      if (double.IsNaN(baseNumber) || double.IsNaN(exponent) || double.IsInfinity(baseNumber) || double.IsInfinity(exponent)) {
        return CalculationResult<double>.Failure("Некорректные числа");
      }

      try {
        double result = Math.Pow(baseNumber, exponent);
        return CalculationResult<double>.Success(result);
      }
      catch (Exception ex) {
        return CalculationResult<double>.Failure($"Ошибка возведения в степень: {ex.Message}");
      }
    }
  }
}
