using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MickeyPearsonMath.src.Core.Results {
  public class CalculationResult<T> {
    public bool IsSuccess { get; set; }
    public T Value { get; set; }
    public string ErrorMessage { get; set; }
    public DateTime Timestamp { get; set; }

    // Фабричные методы для успеха
    public static CalculationResult<T> Success(T data) {
      return new CalculationResult<T> {
        IsSuccess = true,
        Value = data,
        Timestamp = DateTime.Now
      };
    }

    // Фабричные методы для ошибок (без generic-параметра!)
    public static CalculationResult<T> Failure(string error) {
      return new CalculationResult<T> {
        IsSuccess = false,
        ErrorMessage = error,
        Timestamp = DateTime.Now
      };
    }
  }
}
