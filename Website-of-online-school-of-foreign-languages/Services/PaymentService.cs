using Website_of_online_school_of_foreign_languages.Models;

namespace Website_of_online_school_of_foreign_languages.Services
{
    public class PaymentService : IPaymentService
    {
        public async Task<PaymentResult> ProcessPaymentAsync(Payment payment)
        {
            return new PaymentResult
            {
                Success = true,
                TransactionId = Guid.NewGuid().ToString()
            };
        }
    }
}
