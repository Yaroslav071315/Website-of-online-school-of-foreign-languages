using Website_of_online_school_of_foreign_languages.Models;

namespace Website_of_online_school_of_foreign_languages.Services
{
    public interface IPaymentService
    {
        Task<PaymentResult> ProcessPaymentAsync(Payment payment);
    }
}
