using FluentValidation;

namespace Venice.Orders.Application.Commands;

public class CriarPedidoCommandValidator : AbstractValidator<CriarPedidoCommand>
{
    public CriarPedidoCommandValidator()
    {
        RuleFor(x => x.ClienteId)
            .NotEmpty().WithMessage("ClienteId é obrigatório");

        RuleFor(x => x.Itens)
            .NotEmpty().WithMessage("O pedido deve conter pelo menos um item")
            .Must(itens => itens.All(i => i.Quantidade > 0))
            .WithMessage("A quantidade deve ser maior que zero")
            .Must(itens => itens.All(i => i.PrecoUnitario > 0))
            .WithMessage("O preço unitário deve ser maior que zero");

        RuleForEach(x => x.Itens)
            .ChildRules(item =>
            {
                item.RuleFor(i => i.Produto)
                    .NotEmpty().WithMessage("O nome do produto é obrigatório");
            });
    }
}

