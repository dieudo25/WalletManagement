using WalletManagement.Application.Common.Models;

namespace WalletManagement.Application.Common.Errors;

public static class Errors
{
    public static class Account
    {
        public static Error NotFound(Guid id)
            => Error.NotFound(
                "Account.NotFound",
                $"Account with ID '{id}' was not found");

        public static Error NameAlreadyExists(string name)
            => Error.Conflict(
                "Account.NameExists",
                $"An account with name '{name}' already exists");

        public static Error Archived()
            => Error.Validation(
                "Account.Archived",
                "Cannot perform operations on an archived account");

        public static Error InsufficientFunds(decimal balance, decimal required)
            => Error.Validation(
                "Account.InsufficientFunds",
                $"Insufficient funds. Balance: {balance:C}, Required: {required:C}");

        public static Error CurrencyMismatch(string source, string target)
            => Error.Validation(
                "Account.CurrencyMismatch",
                $"Cannot transfer between accounts with different currencies: {source} → {target}");
    }

    public static class Transaction
    {
        public static Error NotFound(Guid id)
            => Error.NotFound(
                "Transaction.NotFound",
                $"Transaction with ID '{id}' was not found");

        public static Error AlreadyCancelled()
            => Error.Validation(
                "Transaction.AlreadyCancelled",
                "Transaction is already cancelled");

        public static Error InvalidAmount()
            => Error.Validation(
                "Transaction.InvalidAmount",
                "Transaction amount must be greater than zero");
    }

    public static class Category
    {
        public static Error NotFound(Guid id)
            => Error.NotFound(
                "Category.NotFound",
                $"Category with ID '{id}' was not found");

        public static Error TypeMismatch(string categoryType, string transactionType)
            => Error.Validation(
                "Category.TypeMismatch",
                $"Cannot use a '{categoryType}' category for a '{transactionType}' transaction");

        public static Error CannotDeleteWithTransactions()
            => Error.Conflict(
                "Category.HasTransactions",
                "Cannot delete a category that has associated transactions");

        public static Error SystemCategoryCannotBeModified()
            => Error.Validation(
                "Category.SystemCategory",
                "System categories cannot be modified or deleted");
    }

    public static class User
    {
        public static Error NotFound(Guid id)
            => Error.NotFound(
                "User.NotFound",
                $"User with ID '{id}' was not found");

        public static Error EmailAlreadyExists(string email)
            => Error.Conflict(
                "User.EmailExists",
                $"A user with email '{email}' already exists");

        public static Error InvalidCredentials()
            => Error.Unauthorized(
                "User.InvalidCredentials",
                "Invalid email or password");

        public static Error EmailNotVerified()
            => Error.Forbidden(
                "User.EmailNotVerified",
                "Email address must be verified before logging in");

        public static Error InvalidVerificationToken()
            => Error.Validation(
                "User.InvalidToken",
                "Invalid or expired verification token");
    }

    public static class Auth
    {
        public static Error InvalidToken()
            => Error.Unauthorized(
                "Auth.InvalidToken",
                "Invalid or expired token");

        public static Error RefreshTokenNotFound()
            => Error.Unauthorized(
                "Auth.RefreshTokenNotFound",
                "Refresh token not found or has been revoked");
    }
}
