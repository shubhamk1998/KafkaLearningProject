using FluentValidation;
using KafkaLearning.Application.DTOs;
using KafkaLearning.Application.Models;

namespace KafkaLearning.Application.Validators
{
    public class CreateOrderRequestValidator
        : AbstractValidator<CreateOrderRequest>
    {
        public CreateOrderRequestValidator()
        {
            RuleFor(x => x.CustomerId)
                .GreaterThan(0)
                .WithMessage("Customer ID must be greater than zero.");

            RuleFor(x => x.ProductId)
                .GreaterThan(0)
                .WithMessage("Product ID must be greater than zero.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Order quantity must be greater than zero.");

            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .WithMessage("Order amount must be greater than zero.");
        }
    }
}