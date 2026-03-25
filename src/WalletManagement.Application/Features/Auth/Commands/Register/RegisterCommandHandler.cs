using MediatR;
using WalletManagement.Application.Common.Errors;
using WalletManagement.Application.Common.Interfaces;
using WalletManagement.Application.Common.Models;
using WalletManagement.Domain.Entities;
using WalletManagement.Domain.ValueObjects;

namespace WalletManagement.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler
    : IRequestHandler<RegisterCommand, Result<RegisterResult>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<RegisterResult>> Handle(
        RegisterCommand command,
        CancellationToken cancellationToken)
    {
        // Vérifie que l'email n'existe pas déjà
        var emailExists = await _userRepository.EmailExistsAsync(
            command.Email,
            cancellationToken);

        if (emailExists)
            return Errors.User.EmailAlreadyExists(command.Email);

        // Hash le password
        var passwordHash = _passwordHasher.HashPassword(command.Password);

        // Crée l'utilisateur
        var email = Email.Of(command.Email);
        var user = User.Create(
            email,
            passwordHash,
            command.FirstName,
            command.LastName);

        // Persiste
        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new RegisterResult(
            user.ExternalId,
            user.Email.Value,
            "Registration successful. Please verify your email.");
    }
}
