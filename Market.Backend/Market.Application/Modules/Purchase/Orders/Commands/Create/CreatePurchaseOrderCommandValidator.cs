using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Market.Application.Modules.Purchase.Orders.Commands.Create
{
    public class CreatePurchaseOrderCommandValidator:AbstractValidator<CreatePurchaseOrderCommand>
    {
        private static readonly Regex CodeRegex = new(@"^NAB-\d{4}-\d{3}$", RegexOptions.Compiled);
        public CreatePurchaseOrderCommandValidator()
        {
            RuleFor(x => x.Code)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Kod je obavezan")
                .Must(c=>CodeRegex.IsMatch(c.Trim()))
                .WithMessage("Kod mora biti u formatu NAB-GGGG-NNN");


            RuleFor(x => x.SupplierName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Naziv dobavljača je obavezan.")
                .Must(s => s.Trim().Length is >= 3 and <= 80)
                .WithMessage("Naziv dobavljača mora imati od 3 do 80 znakova.");


            RuleFor(x => x.ExpectedDate)
          .Cascade(CascadeMode.Stop)
          .NotEmpty().WithMessage("Očekivani datum je obavezan.")
          .Must(d =>
          {
              var today = DateOnly.FromDateTime(DateTime.UtcNow);
              return d >= today && d <= today.AddDays(60);
          })
          .WithMessage("Očekivani datum mora biti od današnjeg dana do najviše 60 dana unaprijed.");

            RuleFor(x => x.Note)
                .Must(n => n is null || n.Trim().Length <= 200)
                .WithMessage("Napomena može imati najviše 200 znakova.");


            RuleFor(x => x.Items)
          .Cascade(CascadeMode.Stop)
          .NotNull().WithMessage("Stavke su obavezne.")
          .Must(items => items.Count is >= 1 and <= 10)
          .WithMessage("Nabavka mora imati od 1 do 10 stavki.")
          .Must(items => items.Select(i => i.ProductId).Distinct().Count() == items.Count)
          .WithMessage("Isti proizvod se može pojaviti najviše jednom.");

            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.ProductId).GreaterThan(0).WithMessage("Proizvod je obavezan");

                item.RuleFor(i => i.Quantity)
                .InclusiveBetween(1, 500).WithMessage("Kolicina mora biti cijeli broj od 1 do 500");

                item.RuleFor(i => i.PurchasePrice)
                .GreaterThan(0).WithMessage("Nabavna cijena mora biti veca od 0")
                .Must(p => decimal.Round(p, 2) == p).WithMessage("Nabavna cijena moze biti najvise dvije decimale");
            });


        }
    }
}
