using MediatR;
using WalletManagement.Application.Common.Errors;
using WalletManagement.Application.Common.Interfaces;
using WalletManagement.Application.Common.Models;
using WalletManagement.Domain.Entities;
using WalletManagement.Domain.Enums;
using WalletManagement.Domain.ValueObjects;

namespace WalletManagement.Application.Features.Accounts.Commands.CreateAccount;

public class CreateAccountCommandHandler
    : IRequestHandler<CreateAccountCommand, Result<CreateAccountResult>>
{
    private readonly IAccountRepository _accountRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public CreateAccountCommandHandler(
        IAccountRepository accountRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _accountRepository = accountRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<Result<CreateAccountResult>> Handle(
        CreateAccountCommand command,
        CancellationToken cancellationToken)
    {
        // Vérifie que l'utilisateur existe
        var user = await _userRepository.GetByIdAsync(_currentUser.UserId, cancellationToken);
        if (user is null)
            return Errors.User.NotFound(_currentUser.ExternalId);

        // Vérifie qu'un compte avec ce nom n'existe pas déjà
        var nameExists = await _accountRepository.ExistsAsync(
            user.Id,
            command.Name,
            cancellationToken);

        if (nameExists)
            return Errors.Account.NameAlreadyExists(command.Name);

        // Crée l'entité via le domaine
        var accountType = Enum.Parse<AccountType>(command.Type, ignoreCase: true);
        var currency = Currency.Of(command.Currency);

        var account = Account.Create(
            user.Id,
            command.Name,
            accountType,
            currency,
            command.InitialBalance,
            command.Description);

        // Persiste
        await _accountRepository.AddAsync(account, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Retourne le résultat
        return new CreateAccountResult(
            account.ExternalId,
            account.Name,
            account.Type.ToString(),
            account.Balance,
            account.Currency.Code);
    }
}
