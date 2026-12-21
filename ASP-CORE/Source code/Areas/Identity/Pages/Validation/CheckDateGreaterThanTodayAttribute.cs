using System.ComponentModel.DataAnnotations;

namespace _89244020101_DinhThiMyDuyen.Validation;

public class CheckDateGreaterThanTodayAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value == null)
        {
            return new ValidationResult(ErrorMessage ?? "Vui lòng chọn ngày phát hành");
        }

        DateTime dt = (DateTime)value;
        if (dt >= DateTime.UtcNow)
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(ErrorMessage ?? "Dữ liệu ngày phải lớn hơn ngày hôm nay");
    }
}